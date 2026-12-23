using System.ComponentModel;

namespace Tecnocril.WinForms.Forms
{
    internal static class DesignModeHelper
    {
        public static bool IsDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }
}
