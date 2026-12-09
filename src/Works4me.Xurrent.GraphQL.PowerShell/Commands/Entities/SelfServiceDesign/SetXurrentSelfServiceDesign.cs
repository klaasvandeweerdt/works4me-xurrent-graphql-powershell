using System;
using System.Management.Automation;
using Works4me.Xurrent.GraphQL.Mutations;
using Works4me.Xurrent.GraphQL.PowerShell.Client;

namespace Works4me.Xurrent.GraphQL.PowerShell.Commands
{
    /// <summary>
    /// Updates an existing <see cref="SelfServiceDesign"/> through the Xurrent GraphQL API.<br/>
    /// This cmdlet constructs a <see cref="SelfServiceDesignUpdateInput"/> from the provided parameters, executes the operation, and returns a <see cref="SelfServiceDesignUpdatePayload"/> describing the result.<br/>
    /// </summary>
    [Cmdlet(VerbsCommon.Set, "XurrentSelfServiceDesign")]
    [OutputType(typeof(SelfServiceDesignUpdatePayload))]
    public class SetXurrentSelfServiceDesign : XurrentCmdletBase
    {
        /// <summary>
        /// Sets the accent color in dark mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 0, ValueFromPipelineByPropertyName = true)]
        public string? AccentColorDark { get; set; }

        /// <summary>
        /// Sets the accent color in light mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 1, ValueFromPipelineByPropertyName = true)]
        public string? AccentColorLight { get; set; }

        /// <summary>
        /// Sets the accessibility color in dark mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 2, ValueFromPipelineByPropertyName = true)]
        public string? AccessibilityColorDark { get; set; }

        /// <summary>
        /// Sets the accessibility color in light mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 3, ValueFromPipelineByPropertyName = true)]
        public string? AccessibilityColorLight { get; set; }

        /// <summary>
        /// Set to true to promote the Prepared Version to the Active Version. If there was an Active Version, it will be Archived.
        /// </summary>
        [Parameter(Mandatory = false, Position = 4, ValueFromPipelineByPropertyName = true)]
        public bool? Activate { get; set; }

        /// <summary>
        /// Sets the background color in dark mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 5, ValueFromPipelineByPropertyName = true)]
        public string? BackgroundDark { get; set; }

        /// <summary>
        /// Sets the background color in light mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 6, ValueFromPipelineByPropertyName = true)]
        public string? BackgroundLight { get; set; }

        /// <summary>
        /// Sets the button color in dark mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 7, ValueFromPipelineByPropertyName = true)]
        public string? ButtonColorDark { get; set; }

        /// <summary>
        /// Sets the button color in light mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 8, ValueFromPipelineByPropertyName = true)]
        public string? ButtonColorLight { get; set; }

        /// <summary>
        /// Sets the button text color in dark mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 9, ValueFromPipelineByPropertyName = true)]
        public string? ButtonTextColorDark { get; set; }

        /// <summary>
        /// Sets the button text color in light mode of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 10, ValueFromPipelineByPropertyName = true)]
        public string? ButtonTextColorLight { get; set; }

        /// <summary>
        /// A unique identifier for the client performing the mutation.
        /// </summary>
        [Parameter(Mandatory = false, Position = 11, ValueFromPipelineByPropertyName = true)]
        public string? ClientMutationId { get; set; }

        /// <summary>
        /// Sets the CSS stylesheet of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 12, ValueFromPipelineByPropertyName = true)]
        public string? Css { get; set; }

        /// <summary>
        /// Sets the font family of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 13, ValueFromPipelineByPropertyName = true)]
        public string? Font { get; set; }

        /// <summary>
        /// Sets the CSS that loads the fonts of the Prepared Version, such as @font-face rules.
        /// </summary>
        [Parameter(Mandatory = false, Position = 14, ValueFromPipelineByPropertyName = true)]
        public string? Fonts { get; set; }

        /// <summary>
        /// Sets the HTML of the Prepared Version. This is a Liquid template that must contain the &lt;self-service-header&gt; and &lt;self-service-homepage&gt; top-level elements.
        /// </summary>
        [Parameter(Mandatory = false, Position = 15, ValueFromPipelineByPropertyName = true)]
        public string? Html { get; set; }

        /// <summary>
        /// Sets whether the Prepared Version shows the support chat.
        /// </summary>
        [Parameter(Mandatory = false, Position = 16, ValueFromPipelineByPropertyName = true)]
        public bool? ShowSupportChat { get; set; }

        /// <summary>
        /// Set to true to show supportChatDisclaimerMessage as the disclaimer, instead of the default disclaimer.
        /// </summary>
        [Parameter(Mandatory = false, Position = 17, ValueFromPipelineByPropertyName = true)]
        public bool? SupportChatDisclaimerCustom { get; set; }

        /// <summary>
        /// Sets the custom disclaimer of the support chat of the Prepared Version, at most 180 characters. It is required when both supportChatShowDisclaimer and supportChatDisclaimerCustom are true.
        /// </summary>
        [Parameter(Mandatory = false, Position = 18, ValueFromPipelineByPropertyName = true)]
        public string? SupportChatDisclaimerMessage { get; set; }

        /// <summary>
        /// Sets whether the support chat of the Prepared Version shows a disclaimer below its message field.
        /// </summary>
        [Parameter(Mandatory = false, Position = 19, ValueFromPipelineByPropertyName = true)]
        public bool? SupportChatShowDisclaimer { get; set; }

        /// <summary>
        /// Sets the title of the support chat of the Prepared Version.
        /// </summary>
        [Parameter(Mandatory = false, Position = 20, ValueFromPipelineByPropertyName = true)]
        public string? SupportChatTitle { get; set; }

        /// <summary>
        /// Sets the welcome message of the support chat of the Prepared Version. {{first_name}} is replaced by the first name of the person who opens the chat, and {{last_name}} by their last name.
        /// </summary>
        [Parameter(Mandatory = false, Position = 21, ValueFromPipelineByPropertyName = true)]
        public string? SupportChatWelcomeMessage { get; set; }

        /// <summary>
        /// Specifies the <see cref="SelfServiceDesignQuery"/> that defines which fields of the <see cref="SelfServiceDesignUpdatePayload"/> are returned by the mutation.<br/>
        /// If omitted, a default selection is used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 22, ValueFromPipelineByPropertyName = true)]
        public SelfServiceDesignQuery ResponseQuery { get; set; } = new();

        /// <summary>
        /// Specifies the <see cref="XurrentPowerShellClient"/> instance to use for execution.<br/>
        /// If omitted, the first created client instance or active connection will be used.<br/>
        /// </summary>
        [Parameter(Mandatory = false, Position = 23, ValueFromPipelineByPropertyName = true)]
        [ValidateNotNull]
        public XurrentPowerShellClient? Client { get; set; }

        /// <summary>
        /// Executes the mutation by constructing a <see cref="SelfServiceDesignUpdateInput"/> from the bound parameters, submitting it with the provided or default client, and writing the resulting <see cref="SelfServiceDesignUpdatePayload"/> to the pipeline.<br/>
        /// Throws a terminating error if the request fails.<br/>
        /// </summary>
        protected override void OnProcessRecord()
        {
            SelfServiceDesignUpdateInput input = new();

            if (MyInvocation.BoundParameters.ContainsKey(nameof(AccentColorDark)))
                input.AccentColorDark = AccentColorDark;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(AccentColorLight)))
                input.AccentColorLight = AccentColorLight;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(AccessibilityColorDark)))
                input.AccessibilityColorDark = AccessibilityColorDark;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(AccessibilityColorLight)))
                input.AccessibilityColorLight = AccessibilityColorLight;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Activate)))
                input.Activate = Activate;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(BackgroundDark)))
                input.BackgroundDark = BackgroundDark;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(BackgroundLight)))
                input.BackgroundLight = BackgroundLight;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ButtonColorDark)))
                input.ButtonColorDark = ButtonColorDark;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ButtonColorLight)))
                input.ButtonColorLight = ButtonColorLight;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ButtonTextColorDark)))
                input.ButtonTextColorDark = ButtonTextColorDark;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ButtonTextColorLight)))
                input.ButtonTextColorLight = ButtonTextColorLight;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ClientMutationId)))
                input.ClientMutationId = ClientMutationId;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Css)))
                input.Css = Css;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Font)))
                input.Font = Font;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Fonts)))
                input.Fonts = Fonts;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(Html)))
                input.Html = Html;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(ShowSupportChat)))
                input.ShowSupportChat = ShowSupportChat;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportChatDisclaimerCustom)))
                input.SupportChatDisclaimerCustom = SupportChatDisclaimerCustom;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportChatDisclaimerMessage)))
                input.SupportChatDisclaimerMessage = SupportChatDisclaimerMessage;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportChatShowDisclaimer)))
                input.SupportChatShowDisclaimer = SupportChatShowDisclaimer;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportChatTitle)))
                input.SupportChatTitle = SupportChatTitle;

            if (MyInvocation.BoundParameters.ContainsKey(nameof(SupportChatWelcomeMessage)))
                input.SupportChatWelcomeMessage = SupportChatWelcomeMessage;

            try
            {
                XurrentPowerShellClient client = Client ?? XurrentPowerShellClientManager.GetClient();
                SelfServiceDesignUpdatePayload result = client.Client.MutationAsync(input, ResponseQuery).GetAwaiter().GetResult();
                WriteObject(result, false);
            }
            catch (XurrentException ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentSelfServiceDesign), ErrorCategory.NotSpecified, this));
            }
            catch (Exception ex)
            {
                ThrowTerminatingError(new ErrorRecord(ex, nameof(SetXurrentSelfServiceDesign), ErrorCategory.NotSpecified, this));
            }
        }
    }
}
