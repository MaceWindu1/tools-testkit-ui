import { DeepInsertError, DeepInsertService, Record } from '../../src/data';
import { MetadataRepository, RecordRepository } from '../../src/repositories';

function mockRecord(
  metadataRepo: jasmine.SpyObj<MetadataRepository>,
  recordRepo: jasmine.SpyObj<RecordRepository>,
): Record {
  metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo('customerid_account');
  metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
  metadataRepo.getTargetsForLookupProperty.and.resolveTo(['contact']);
  recordRepo.upsertRecord
    .and.returnValues(
      Promise.resolve({ id: '<company-id>', entityType: 'account' }),
      Promise.resolve({ id: '<contact-id>', entityType: 'contact' }),
      Promise.resolve({ id: '<account-id>', entityType: 'account' }),
      Promise.resolve({ id: '<opportunity-id>', entityType: 'opportunity' }),
    );

  return {
    name: 'Sample Account',
    opportunity_customer_accounts: [
      {
        name: 'Test Opportunity associated to Sample Account',
      },
    ],
    primarycontactid: {
      firstname: 'John',
      lastname: 'Smith',
      masterid: {
        firstname: 'Jim',
        lastname: 'Smith',
      },
    },
  };
}

describe('DeepInsertService', () => {
  let recordRepo: jasmine.SpyObj<RecordRepository>;
  let metadataRepo: jasmine.SpyObj<MetadataRepository>;
  let deepInsertService: DeepInsertService;

  beforeEach(() => {
    recordRepo = jasmine.createSpyObj<RecordRepository>('RecordRepository',
      [
        'deleteRecord',
        'retrieveRecord',
        'upsertRecord',
        'updateRecord',
        'associateManyToManyRecords',
      ]);
    metadataRepo = jasmine.createSpyObj<MetadataRepository>('MetadataRepository',
      [
        'getEntitySetForEntity',
        'getTargetsForLookupProperty',
        'getLookupPropertyForCollectionProperty',
        'getRelationshipMetadata',
      ]);

    deepInsertService = new DeepInsertService(metadataRepo, recordRepo);
  });

  describe('.deepInsert(logicalName, record)', () => {
    it('creates each object in the object graph', async () => {
      const testRecord = mockRecord(metadataRepo, recordRepo);

      await deepInsertService.deepInsert('account', testRecord, {});

      expect(recordRepo.upsertRecord.calls.count()).toBe(4);
    });

    it('replaces nested objects with @odata.bind associations', async () => {
      const entitySetName = 'contacts';
      const contactId = '<contact-id>';
      metadataRepo.getTargetsForLookupProperty.and.resolveTo(['contact']);
      metadataRepo.getEntitySetForEntity.and.resolveTo(entitySetName);
      recordRepo.upsertRecord.and.returnValues(
        Promise.resolve({ id: contactId, entityType: 'contact' }),
        Promise.resolve({ id: '<account-id>', entityType: 'account' }),
      );

      await deepInsertService.deepInsert('account',
        {
          name: 'Sample Account',
          primarycontactid:
          {
            firstname: 'John',
            lastname: 'Smith',
          },
        },
        {});

      expect(recordRepo.upsertRecord.calls.mostRecent().args[1]['primarycontactid@odata.bind'])
        .toBe(`/${entitySetName}(${contactId})`);
    });

    it('replaces @alias.bind', async () => {
      const entitySetName = 'contacts';
      const contactId = '<contact-id>';
      const createdRecordsByAlias: { [alias: string]: Xrm.LookupValue } = { 'a contact': { id: contactId, entityType: 'contact' } };
      metadataRepo.getEntitySetForEntity.and.resolveTo(entitySetName);

      await deepInsertService.deepInsert('account',
        {
          name: 'Sample Account',
          'primarycontactid@alias.bind': 'a contact',
        }, createdRecordsByAlias);

      expect(recordRepo.upsertRecord.calls.mostRecent().args[1]['primarycontactid@odata.bind'])
        .toBe(`/${entitySetName}(${contactId})`);
    });

    it('throws an error when @alias.bind alias is not found', async () => {
      const deepInsert = {
        name: 'Sample Account',
        'primarycontactid@alias.bind': 'a contact',
      };

      const deepInsertPromise = deepInsertService.deepInsert('account', deepInsert, {});

      await expectAsync(deepInsertPromise).toBeRejectedWithError(Error, /.* record with the alias 'a contact' has not been created/);
    });

    it('removes nested arrays from the record', async () => {
      metadataRepo.getEntitySetForEntity.and.resolveTo('accounts');
      metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo('customerid_account');
      recordRepo.upsertRecord.and.resolveTo({
        entityType: 'account',
        id: 'accountid',
      });

      const testRecord: Record = {
        name: 'Sample Account',
        opportunity_customer_accounts: [
          {
            name: 'Test Opportunity associated to Sample Account',
          },
        ],
      };

      await deepInsertService.deepInsert('account', testRecord, {});

      expect(recordRepo.upsertRecord.calls.first().args[1].opportunity_customer_accounts)
        .toBeUndefined();
    });

    it('creates records in nested arrays with @odata.bind associations back to the parent object', async () => {
      const navigationProperty = 'customerid_account';
      const entitySet = 'accounts';
      const createdRecord: Xrm.LookupValue = {
        entityType: 'account',
        id: 'accountid',
      };
      metadataRepo.getEntitySetForEntity.and
        .resolveTo(entitySet);
      metadataRepo.getRelationshipMetadata.and
        .resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and
        .resolveTo(navigationProperty);
      recordRepo.upsertRecord.and.resolveTo(createdRecord);
      const testRecord: Record = {
        name: 'Sample Account',
        opportunity_customer_accounts: [
          {
            name: 'Test Opportunity associated to Sample Account',
          },
        ],
      };

      await deepInsertService.deepInsert('account', testRecord, {});

      expect(recordRepo.upsertRecord.calls.mostRecent().args[1][`${navigationProperty}@odata.bind`])
        .toBe(`/${entitySet}(${createdRecord.id})`);
    });

    it('creates and associates many-to-many records', async () => {
      const manyToManyNavigationProp = 'many_to_many';
      const relatedRecords = [{ name: 'Many to many record' }];
      const rootEntitySet = 'accounts';
      const rootReference: Xrm.LookupValue = { entityType: 'account', id: 'accountid' };
      const relatedReference: Xrm.LookupValue = { entityType: 'contact', id: 'contactid' };
      metadataRepo.getEntitySetForEntity.and.resolveTo(rootEntitySet);
      metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'ManyToManyRelationship' } as Xrm.Metadata.NToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo(manyToManyNavigationProp);
      recordRepo.upsertRecord.and.returnValues(
        Promise.resolve(rootReference),
        Promise.resolve(relatedReference),
      );
      const testRecord: Record = { name: 'Account', [manyToManyNavigationProp]: relatedRecords };

      await deepInsertService.deepInsert('account', testRecord, {});

      expect(recordRepo.associateManyToManyRecords)
        .toHaveBeenCalledWith(rootReference, [relatedReference], manyToManyNavigationProp);
    });

    it("queries for nested object's entity set name", async () => {
      metadataRepo.getTargetsForLookupProperty.and.resolveTo(['contact']);
      metadataRepo.getEntitySetForEntity.and
        .returnValues(Promise.resolve('contacts'), Promise.resolve('accounts'));
      recordRepo.upsertRecord
        .and.returnValues(
          Promise.resolve({ id: '<contact-id>', entityType: 'contact' }),
          Promise.resolve({ id: '<account-id>', entityType: 'account' }),
        );

      await deepInsertService.deepInsert('account',
        {
          name: 'Sample Account',
          primarycontactid:
          {
            firstname: 'John',
            lastname: 'Smith',
          },
        },
        {});

      expect(metadataRepo.getEntitySetForEntity).toHaveBeenCalledTimes(1);
    });

    it('returns an entity reference for each created record', async () => {
      metadataRepo.getTargetsForLookupProperty.and.resolveTo(['contact']);
      const expectedEntityReference = { id: '<contact-id>', entityType: 'contact' };
      const createResponses = [
        Promise.resolve({ id: '<account-id>', entityType: 'account' }),
        Promise.resolve(expectedEntityReference),
      ];
      recordRepo.upsertRecord
        .and.returnValues(...createResponses);

      const entityReference = await deepInsertService.deepInsert('account',
        {
          name: 'Sample Account',
          primarycontactid:
          {
            firstname: 'John',
            lastname: 'Smith',
          },
        },
        {});

      expect(entityReference.record.reference).toBe(expectedEntityReference);
    });

    it('overrides the default repository with the one passed as an argument (if provided)', async () => {
      const newRecordRepo = jasmine.createSpyObj<RecordRepository>('RecordRepository', ['upsertRecord']);
      const testRecord = mockRecord(metadataRepo, newRecordRepo);

      await deepInsertService.deepInsert('account', testRecord, {}, newRecordRepo);

      expect(newRecordRepo.upsertRecord.calls.count()).toBe(4);
    });

    it('throws when the target entity can not be determined for a lookup record', async () => {
      metadataRepo.getTargetsForLookupProperty.and.resolveTo(['contact', 'account']);

      await expectAsync(deepInsertService.deepInsert('account',
        {
          primarycontactid:
            {
              firstname: 'John',
              lastname: 'Smith',
            },
        },
        {})).toBeRejectedWithError('Unable to determine target entity for primarycontactid.');
    });

    it('correctly determines the target entity for customer fields', async () => {
      metadataRepo.getTargetsForLookupProperty.withArgs('account', 'customer_contact').and.resolveTo(null);
      metadataRepo.getTargetsForLookupProperty.withArgs('account', 'customer').and.resolveTo(['contact', 'account']);
      recordRepo.upsertRecord
        .and.returnValues(
          Promise.resolve({ id: '<contact-id>', entityType: 'contact' }),
          Promise.resolve({ id: '<account-id>', entityType: 'account' }),
        );

      await deepInsertService.deepInsert('account',
        {
          customer_contact:
            {
              firstname: 'John',
              lastname: 'Smith',
            },
        },
        {});

      expect(recordRepo.upsertRecord.calls.first().args[0]).toBe('contact');
    });

    it('creates an inactive record active and then sets its state', async () => {
      recordRepo.upsertRecord.and.resolveTo({ id: '<contact-id>', entityType: 'contact' });

      await deepInsertService.deepInsert('contact', { lastname: 'Inactive', statecode: 1, statuscode: 2 }, {});

      expect(recordRepo.upsertRecord.calls.first().args[1]).toEqual({ lastname: 'Inactive' });
      expect(recordRepo.updateRecord)
        .toHaveBeenCalledWith('contact', '<contact-id>', { statecode: 1, statuscode: 2 });
    });

    it('sets the state of an inactive record after creating its related records', async () => {
      metadataRepo.getEntitySetForEntity.and.resolveTo('accounts');
      metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo('customerid_account');
      recordRepo.upsertRecord.and.resolveTo({ id: '<account-id>', entityType: 'account' });
      recordRepo.updateRecord.and.callFake(async () => {
        expect(recordRepo.upsertRecord.calls.count()).toBe(2);
        return { id: '<account-id>', entityType: 'account' };
      });

      await deepInsertService.deepInsert('account',
        {
          name: 'Inactive Account',
          statecode: 1,
          opportunity_customer_accounts: [{ name: 'Opportunity of the inactive account' }],
        },
        {});

      expect(recordRepo.updateRecord).toHaveBeenCalledOnceWith('account', '<account-id>', { statecode: 1 });
    });

    it('creates an active record with its state', async () => {
      recordRepo.upsertRecord.and.resolveTo({ id: '<contact-id>', entityType: 'contact' });
      recordRepo.retrieveRecord.and.resolveTo({ statuscode: 1 });

      await deepInsertService.deepInsert('contact', { lastname: 'Active', statecode: 0, statuscode: 1 }, {});

      expect(recordRepo.upsertRecord.calls.first().args[1]).toEqual({ lastname: 'Active', statecode: 0, statuscode: 1 });
      expect(recordRepo.updateRecord).not.toHaveBeenCalled();
    });

    it('sets the status reason of an active record again when the server changed it on create', async () => {
      recordRepo.upsertRecord.and.resolveTo({ id: '<contract-id>', entityType: 'talxis_contract' });
      recordRepo.retrieveRecord.and.resolveTo({ statuscode: 100000001 });

      await deepInsertService.deepInsert('talxis_contract', { talxis_name: 'Active', statecode: 0, statuscode: 1 }, {});

      expect(recordRepo.retrieveRecord).toHaveBeenCalledOnceWith('talxis_contract', '<contract-id>', '?$select=statuscode');
      expect(recordRepo.updateRecord).toHaveBeenCalledOnceWith('talxis_contract', '<contract-id>', { statuscode: 1 });
    });

    it('does not read the status of a record created without a status reason', async () => {
      recordRepo.upsertRecord.and.resolveTo({ id: '<contact-id>', entityType: 'contact' });

      await deepInsertService.deepInsert('contact', { lastname: 'Default' }, {});

      expect(recordRepo.retrieveRecord).not.toHaveBeenCalled();
      expect(recordRepo.updateRecord).not.toHaveBeenCalled();
    });

    it('fallsback to @logicalName if targets are not found', async () => {
      metadataRepo.getTargetsForLookupProperty.and.resolveTo(null);
      recordRepo.upsertRecord
        .and.returnValues(
          Promise.resolve({ id: '<contact-id>', entityType: 'contact' }),
          Promise.resolve({ id: '<account-id>', entityType: 'account' }),
        );

      await deepInsertService.deepInsert('account',
        {
          primarycontactid:
          {
            '@logicalName': 'contact',
            firstname: 'John',
            lastname: 'Smith',
          },
        },
        {});

      expect(recordRepo.upsertRecord.calls.count()).toBe(2);
      expect(recordRepo.upsertRecord.calls.first().args[0]).toBe('contact');
    });

    it('references the records created before a related record failed', async () => {
      const account = { id: '<account-id>', entityType: 'account' };
      metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo('customerid_account');
      recordRepo.upsertRecord.and.returnValues(
        Promise.resolve(account),
        Promise.reject(new Error('A duplicate record cannot be created.')),
      );

      const error = await deepInsertService.deepInsert('account', {
        name: 'Sample Account',
        opportunity_customer_accounts: [{ name: 'Test Opportunity' }],
      }, {}).catch((e: unknown) => e);

      expect(error).toEqual(jasmine.any(DeepInsertError));
      expect((error as DeepInsertError).message).toBe('A duplicate record cannot be created.');
      expect((error as DeepInsertError).createdRecords).toEqual([account]);
    });

    it('waits for the related records still being created before it fails', async () => {
      const account = { id: '<account-id>', entityType: 'account' };
      const secondOpportunity = { id: '<opportunity-id>', entityType: 'opportunity' };
      metadataRepo.getRelationshipMetadata.and.resolveTo({ RelationshipType: 'OneToManyRelationship' } as Xrm.Metadata.OneToNRelationshipMetadata);
      metadataRepo.getLookupPropertyForCollectionProperty.and.resolveTo('customerid_account');
      recordRepo.upsertRecord.and.returnValues(
        Promise.resolve(account),
        Promise.reject(new Error('A duplicate record cannot be created.')),
        new Promise((resolve) => { setTimeout(() => resolve(secondOpportunity), 20); }),
      );

      const error = await deepInsertService.deepInsert('account', {
        name: 'Sample Account',
        opportunity_customer_accounts: [{ name: 'First Opportunity' }, { name: 'Second Opportunity' }],
      }, {}).catch((e: unknown) => e);

      expect((error as DeepInsertError).createdRecords).toEqual([account, secondOpportunity]);
    });
  });
});
