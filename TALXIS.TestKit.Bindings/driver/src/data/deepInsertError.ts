/**
 * The error of a deep insert that failed part way, with references to the records it created
 * before it failed, so that they can be cleaned up.
 *
 * @export
 * @class DeepInsertError
 */
export default class DeepInsertError extends Error {
  public readonly createdRecords: Xrm.LookupValue[];

  /**
   * Creates an instance of DeepInsertError with the message of the error that failed the insert.
   * @param {unknown} cause The error that failed the insert.
   * @param {Xrm.LookupValue[]} createdRecords References to the records created before it failed.
   * @memberof DeepInsertError
   */
  constructor(cause: unknown, createdRecords: Xrm.LookupValue[]) {
    super(cause instanceof Error ? cause.message : String(cause));
    this.name = 'DeepInsertError';
    this.createdRecords = createdRecords;
  }
}
