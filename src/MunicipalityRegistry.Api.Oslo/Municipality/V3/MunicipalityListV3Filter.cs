namespace MunicipalityRegistry.Api.Oslo.Municipality.V3
{
    using Be.Vlaanderen.Basisregisters.Api.Search.Filtering;
    using Query;

    public class MunicipalityListV3Filter
    {
        public string NisCode { get; set; } = string.Empty;
        public string MunicipalityName { get; set; } = string.Empty;
        public string NameDutch { get; set; } = string.Empty;
        public string NameFrench { get; set; } = string.Empty;
        public string NameGerman { get; set; } = string.Empty;
        public string NameEnglish { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public static class MunicipalityListV3FilterExtensions
    {
        public static FilteringHeader<MunicipalityListFilter> ToMunicipalityListFilter(this FilteringHeader<MunicipalityListV3Filter?> filtering)
            => new FilteringHeader<MunicipalityListFilter>(
                filtering.Filter is null
                    ? null!
                    : new MunicipalityListFilter
                    {
                        NisCode = filtering.Filter.NisCode,
                        MunicipalityName = filtering.Filter.MunicipalityName,
                        NameDutch = filtering.Filter.NameDutch,
                        NameFrench = filtering.Filter.NameFrench,
                        NameGerman = filtering.Filter.NameGerman,
                        NameEnglish = filtering.Filter.NameEnglish,
                        Status = filtering.Filter.Status,
                        IsFlemishRegion = false
                    });
    }
}
