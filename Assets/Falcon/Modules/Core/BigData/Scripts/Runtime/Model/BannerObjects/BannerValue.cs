/*
 * Author: leehuyyhoangg
 * Email: hoanglh@falcongames.com
 * Company: Falcon Games
 * Date: 2025-06-12
 */
// ReSharper disable once CheckNamespace
namespace Falcon.Modules.Core.BigData
{
    public struct BannerValue
    {
        public double AdRev { get; private set; }
        public double? AdLtv { get; private set; }

        public void Update(double adRev, double? adLtv)
        {
            AdRev += adRev;
            if (adLtv != null)
            {
                AdLtv = adLtv;
            }
        }
    }
}