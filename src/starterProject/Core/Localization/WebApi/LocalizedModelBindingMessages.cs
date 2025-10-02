using System.Globalization;
using ArchForge.Core.Localization.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ArchForge.Core.Localization.WebApi;

public sealed class LocalizedModelBindingMessages : IConfigureOptions<MvcOptions>
{
    private readonly IHttpContextAccessor _http;
    private const string SectionName = "ModelBindings";

    public LocalizedModelBindingMessages(IHttpContextAccessor http) { _http = http; }

    public void Configure(MvcOptions options)
    {
        var p = options.ModelBindingMessageProvider;

        p.SetAttemptedValueIsInvalidAccessor((value, name) => GetLocalizedMessage("AttemptedValueIsInvalid", new { name, value }));
        p.SetValueIsInvalidAccessor(value => GetLocalizedMessage("ValueIsInvalid", new { value }));
        p.SetValueMustBeANumberAccessor(name => GetLocalizedMessage("ValueMustBeANumber", new { name }));
        p.SetMissingBindRequiredValueAccessor(name => GetLocalizedMessage("MissingBindRequiredValue", new { name }));
        p.SetMissingKeyOrValueAccessor(() => GetLocalizedMessage("MissingKeyOrValue"));
        p.SetUnknownValueIsInvalidAccessor(name => GetLocalizedMessage("UnknownValueIsInvalid", new { name }));
        p.SetValueMustNotBeNullAccessor(name => GetLocalizedMessage("ValueMustNotBeNull", new { name }));
        p.SetNonPropertyAttemptedValueIsInvalidAccessor(value => GetLocalizedMessage("NonPropertyAttemptedValueIsInvalid", new { value }));
        p.SetNonPropertyUnknownValueIsInvalidAccessor(() => GetLocalizedMessage("NonPropertyUnknownValueIsInvalid"));
        p.SetNonPropertyValueMustBeANumberAccessor(() => GetLocalizedMessage("NonPropertyValueMustBeANumber"));
        p.SetMissingRequestBodyRequiredValueAccessor(() => GetLocalizedMessage("MissingRequestBodyRequiredValue"));
    }

    private string GetLocalizedMessage(string key, object? tokens = null)
    {
        var ctx = _http.HttpContext;
        var localizationService = ctx?.RequestServices.GetService(typeof(ILocalizationService)) as ILocalizationService;

        if (localizationService != null && (localizationService.AcceptLocales == null || localizationService.AcceptLocales.Count == 0))
        {
            var two = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            localizationService.AcceptLocales = two.Equals("tr", StringComparison.OrdinalIgnoreCase) ? ["tr", "en"] : ["en", "tr"];
        }

        string? localized = null;
        if (localizationService != null)
        {
            localized = localizationService.GetLocalizedAsync(key, SectionName).GetAwaiter().GetResult();
        }

        return ReplaceTokens(localized ?? key, tokens);
    }

    private static string ReplaceTokens(string s, object? tokens)
    {
        if (tokens == null) return s;
        foreach (var prop in tokens.GetType().GetProperties())
        {
            var name = prop.Name;
            var val = prop.GetValue(tokens)?.ToString() ?? "";
            s = s.Replace($"{{{name}}}", val, StringComparison.Ordinal);
        }
        return s;
    }
}
