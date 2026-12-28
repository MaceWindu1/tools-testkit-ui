namespace TALXIS.TestKit.Bindings.Configuration
{
    /// <summary>
    /// A user that tests can run as.
    /// </summary>
    public class UserConfiguration
    {
        /// <summary>
        /// Gets or sets the username of the user.
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Gets or sets the password of the user.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the alias of the user (used to retrieve from configuration).
        /// </summary>
        public string Alias { get; set; }

        /// <summary>
        /// Gets or sets the OTP token of the user.
        /// </summary>
        public string OtpToken { get; set; }

        /// <summary>
        /// Gets or sets the identity provider to sign in to a TALXIS Portal with: the id or the label of its button on the
        /// Azure AD B2C sign-in page (e.g. an organization that signs in with its Microsoft Entra ID). Without it the user
        /// signs in with the page's local-account form.
        /// </summary>
        public string IdentityProvider { get; set; }
    }
}