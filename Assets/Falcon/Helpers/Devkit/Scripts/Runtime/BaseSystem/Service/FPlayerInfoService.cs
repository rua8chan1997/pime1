/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */

// ReSharper disable once CheckNamespace
namespace Falcon.Helpers.Devkit
{
    /// <summary>
    /// Provides a centralized access point for all player-related information and data repositories.
    /// This service acts as a facade, consolidating access to various player data categories
    /// such as advertising, general profile, in-app purchases, custom properties, and session details.
    /// </summary>
    /// <remarks>
    /// As a singleton inheriting from <see cref="MySingleton{T}"/>, <see cref="FPlayerInfoService"/>
    /// ensures that there's only one instance providing consistent access to player data throughout the application.
    /// This design promotes modularity and makes it easier to manage player data dependencies.
    /// </remarks>
    public class FPlayerInfoService : MySingleton<FPlayerInfoService>
    {
    }
}