using System.ComponentModel.DataAnnotations;

namespace CallsOnlineMeetingsBotBackend.Configurations
{
    /// <summary>
    /// Options for configuring Microsoft Graph and bot-related settings.
    /// Bound from configuration section "Graph".
    /// </summary>
    public class GraphOptions
    {
        // PUBLIC_INTERFACE
        /// <summary>
        /// Azure AD tenant ID where the application is registered.
        /// Example: 00000000-0000-0000-0000-000000000000
        /// </summary>
        [Required]
        public string? TenantId { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Application (client) ID of the Azure AD app registration.
        /// Example: 00000000-0000-0000-0000-000000000000
        /// </summary>
        [Required]
        public string? ClientId { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Client secret for the app registration.
        /// In production use environment variables or a secret store, not files.
        /// </summary>
        public string? ClientSecret { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Base URL for the Microsoft Graph service.
        /// Defaults to https://graph.microsoft.com.
        /// </summary>
        public string GraphBaseUrl { get; set; } = "https://graph.microsoft.com";

        // PUBLIC_INTERFACE
        /// <summary>
        /// External base URL at which this bot backend is reachable (used for webhooks/callbacks).
        /// Example: https://your-bot-host.example.com
        /// </summary>
        public string? BotBaseUrl { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Opaque client state used for validating Microsoft Graph subscription notifications.
        /// </summary>
        public string? SubscriptionsClientState { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Optional Teams app ID if applicable to the deployment.
        /// </summary>
        public string? TeamsAppId { get; set; }

        // PUBLIC_INTERFACE
        /// <summary>
        /// Optional resource account user ID for call/meeting scenarios.
        /// </summary>
        public string? ResourceAccountUserId { get; set; }
    }
}
