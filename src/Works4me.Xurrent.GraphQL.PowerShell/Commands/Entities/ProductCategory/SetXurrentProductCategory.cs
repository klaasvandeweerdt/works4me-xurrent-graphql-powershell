using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.Mutations;
using Works4me.Xurrent.GraphQL.PowerShell.Client;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Updates an existing <see cref="ProductCategory"/> through the Xurrent GraphQL API.<br/>
    /// This cmdlet constructs a <see cref="ProductCategoryUpdateInput"/> from the provided parameters, executes the operation, and returns a <see cref="ProductCategoryUpdatePayload"/> describing the result.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.Set, "XurrentProductCategory")]
    [OutputType(typeof(ProductCategoryUpdatePayload))]
    public class SetXurrentProductCategory : XurrentCmdletBase
    {
        /// <summary>
        /// The node ID of the record to update.
        /// </summary>
        [Parameter(Mandatory = true, Position = 0, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNullOrEmpty]
        public string Id { get; set; } = string.Empty;

        /// <summary>
        /// Identifier of the UI extension that the products in this category get for their configuration items. When it changes, the products that use it change with it.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        public string? CiUiExtensionId { get; set; }

        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        public string? ClientMutationId { get; set; }

        /// <summary>
        /// Whether the product category may not be related to any more products.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Used to include the product category in a group.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        public string? Group { get; set; }

        /// <summary>
        /// The name of the product category.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        public string? Name { get; set; }

        /// <summary>
        /// The hyperlink to the image file for the record. This may be a 'data URL', allowing the image to be supplied directly without requiring a separate upload first.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        public Uri? PictureUri { get; set; }

        /// <summary>
        /// Number of days before the end of support date to flag a configuration item for review.
        /// </summary>
        [Parameter(Mandatory = false, Position = 7, ValueFromPipelineByPropertyName = true)]
        public long? ReviewEndOfSupportDays { get; set; }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the end-of-support date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [Parameter(Mandatory = false, Position = 8, ValueFromPipelineByPropertyName = true)]
        public string? ReviewEndOfSupportTemplateId { get; set; }

        /// <summary>
        /// Number of days since the in use since date to flag a configuration item for review.
        /// </summary>
        [Parameter(Mandatory = false, Position = 9, ValueFromPipelineByPropertyName = true)]
        public long? ReviewInUseSinceDays { get; set; }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the in-use-since date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [Parameter(Mandatory = false, Position = 10, ValueFromPipelineByPropertyName = true)]
        public string? ReviewInUseSinceTemplateId { get; set; }

        /// <summary>
        /// Number of days since last seen to flag a configuration item for review.
        /// </summary>
        [Parameter(Mandatory = false, Position = 11, ValueFromPipelineByPropertyName = true)]
        public long? ReviewLastSeenDays { get; set; }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the last-seen date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [Parameter(Mandatory = false, Position = 12, ValueFromPipelineByPropertyName = true)]
        public string? ReviewLastSeenTemplateId { get; set; }

        /// <summary>
        /// Number of days before license expiry to flag a configuration item for review.
        /// </summary>
        [Parameter(Mandatory = false, Position = 13, ValueFromPipelineByPropertyName = true)]
        public long? ReviewLicenseExpiryDays { get; set; }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the license-expiry date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [Parameter(Mandatory = false, Position = 14, ValueFromPipelineByPropertyName = true)]
        public string? ReviewLicenseExpiryTemplateId { get; set; }

        /// <summary>
        /// Number of days before warranty expiry to flag a configuration item for review.
        /// </summary>
        [Parameter(Mandatory = false, Position = 15, ValueFromPipelineByPropertyName = true)]
        public long? ReviewWarrantyExpiryDays { get; set; }

        /// <summary>
        /// Identifier of the request template used to create a request straight away when a lifecycle review is flagged for the warranty-expiry date. Leave empty to have the review wait in the Lifecycle Reviews queue. The template must have the category Incident, RFC, RFI, Other or Case, or no category in an account that uses case management.
        /// </summary>
        [Parameter(Mandatory = false, Position = 16, ValueFromPipelineByPropertyName = true)]
        public string? ReviewWarrantyExpiryTemplateId { get; set; }

        /// <summary>
        /// Used to select a set of rules that are to be applied to the products to which the product category is related, as well as the configuration items that are related to those products. The selected rule set dictates which fields are available for these product and configuration items.
        /// </summary>
        [Parameter(Mandatory = false, Position = 17, ValueFromPipelineByPropertyName = true)]
        public ProductCategoryRuleSet? RuleSet { get; set; }

        /// <summary>
        /// An identifier for the client application submitting the resource or the name of an external system.
        /// </summary>
        [Parameter(Mandatory = false, Position = 18, ValueFromPipelineByPropertyName = true)]
        public string? Source { get; set; }

        /// <summary>
        /// The unique identifier of the resource in an external system.
        /// </summary>
        [Parameter(Mandatory = false, Position = 19, ValueFromPipelineByPropertyName = true)]
        public string? SourceID { get; set; }

        /// <summary>
        /// UI extension that is to be applied to the record.
        /// </summary>
        [Parameter(Mandatory = false, Position = 20, ValueFromPipelineByPropertyName = true)]
        public string? UiExtensionId { get; set; }

        /// <summary>
        /// Specifies the <see cref="ProductCategoryQuery"/> that defines which fields of the <see cref="ProductCategoryUpdatePayload"/> are returned by the mutation.<br/>
        /// If omitted, a default selection is used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 21, ValueFromPipelineByPropertyName = true)]
        public ProductCategoryQuery ResponseQuery { get; set; } = new();

        /// <summary>
        /// Specifies the <see cref="XurrentPowerShellClient"/> instance to use for execution.<br/>
        /// If omitted, the first created client instance or active connection will be used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 22, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public XurrentPowerShellClient? Client { get; set; }

        /// <summary>
        /// Executes the mutation by constructing a <see cref="ProductCategoryUpdateInput"/> from the bound parameters, submitting it with the provided or default client, and writing the resulting <see cref="ProductCategoryUpdatePayload"/> to the pipeline.<br/>
        /// Throws a terminating error if the request fails.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            ProductCategoryUpdateInput input = new();

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Id)))
                input.Id = Id;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(CiUiExtensionId)))
                input.CiUiExtensionId = CiUiExtensionId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ClientMutationId)))
                input.ClientMutationId = ClientMutationId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Disabled)))
                input.Disabled = Disabled;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Group)))
                input.Group = Group;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Name)))
                input.Name = Name;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(PictureUri)))
                input.PictureUri = PictureUri;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewEndOfSupportDays)))
                input.ReviewEndOfSupportDays = ReviewEndOfSupportDays;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewEndOfSupportTemplateId)))
                input.ReviewEndOfSupportTemplateId = ReviewEndOfSupportTemplateId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewInUseSinceDays)))
                input.ReviewInUseSinceDays = ReviewInUseSinceDays;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewInUseSinceTemplateId)))
                input.ReviewInUseSinceTemplateId = ReviewInUseSinceTemplateId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewLastSeenDays)))
                input.ReviewLastSeenDays = ReviewLastSeenDays;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewLastSeenTemplateId)))
                input.ReviewLastSeenTemplateId = ReviewLastSeenTemplateId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewLicenseExpiryDays)))
                input.ReviewLicenseExpiryDays = ReviewLicenseExpiryDays;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewLicenseExpiryTemplateId)))
                input.ReviewLicenseExpiryTemplateId = ReviewLicenseExpiryTemplateId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewWarrantyExpiryDays)))
                input.ReviewWarrantyExpiryDays = ReviewWarrantyExpiryDays;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ReviewWarrantyExpiryTemplateId)))
                input.ReviewWarrantyExpiryTemplateId = ReviewWarrantyExpiryTemplateId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(RuleSet)))
                input.RuleSet = RuleSet;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Source)))
                input.Source = Source;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SourceID)))
                input.SourceID = SourceID;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(UiExtensionId)))
                input.UiExtensionId = UiExtensionId;

            try
            {
                XurrentPowerShellClient client = Client ?? XurrentPowerShellClientManager.GetClient();
                ProductCategoryUpdatePayload result = client.Client.MutationAsync(input, ResponseQuery).GetAwaiter().GetResult();
                WriteObject(result, false);
            }
            catch (XurrentException ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentProductCategory), ErrorCategory.NotSpecified, this));
            }
            catch (Exception ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentProductCategory), ErrorCategory.NotSpecified, this));
            }
        }
    }
}
