using System.Globalization;

namespace PlantillaArquitectura.FrontEnd.UI.Intranet.Shared
{
    public partial class CultureSelector
    {
        public record CultureOption(string Code, string Label);

        protected List<CultureOption> CultureOptions { get; } =
        [
            new("es-ES", "ES"),
            new("eu-ES", "EU")
        ];

        protected string CurrentLabel =>
            CultureOptions.FirstOrDefault(c => c.Code == SelectedCultureName)?.Label ?? SelectedCultureName;

        protected IEnumerable<CultureOption> FilteredOptions =>
            CultureOptions.Where(c => c.Code != SelectedCultureName);

        protected void OnCultureChange(object value)
        {
            if (value is string code)
                SelectedCultureName = code;
        }

        protected string SelectedCultureName
        {
            get => CultureInfo.CurrentCulture.Name;
            set
            {
                if (value != CultureInfo.CurrentCulture.Name)
                    Culture = new CultureInfo(value);
            }
        }

        private CultureInfo Culture
        {
            get => CultureInfo.CurrentCulture;
            set
            {
                if (CultureInfo.CurrentCulture != value)
                {
                    var uri = new Uri(Navigation.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
                    var cultureEscape = Uri.EscapeDataString(value.Name);
                    var uriEscape = Uri.EscapeDataString(uri);
                    Navigation.NavigateTo($"Culture/Set?culture={cultureEscape}&redirectUri={uriEscape}", forceLoad: true);
                }
            }
        }
    }
}
