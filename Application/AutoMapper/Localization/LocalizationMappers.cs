using Data.Service;
using Domain.Models.Base.Extentions.Localization;

namespace Application.AutoMapper.Localization
{
    /// <summary>
    /// Uses Ilocalize interfaces to 
    /// </summary>
    public class LocalizationMappers
    {
        public static string? MapLocalizedName(ILocalizedName localizedEntity, string languageKey)
        {
            return languageKey switch
            {
                "en" => localizedEntity.EnName,
                "ar" => localizedEntity.ArName,
                _ => localizedEntity.EnName//throw new NotImplementedException("Localtization not supported")
            };
        }

        public static string? MapLocalizedDescription(ILocalizedDescription localizedEntity, string languageKey)
        {
            return languageKey switch
            {
                "en" => localizedEntity.EnDescription,
                "ar" => localizedEntity.ArDescription,
                _ => localizedEntity.EnDescription,//throw new NotImplementedException("Localtization not supported")
            };
        }
        
        public static string? MapLocalizedContent(ILocalizedContent localizedEntity, string languageKey)
        {
            return languageKey switch
            {
                "en" => localizedEntity.EnContent,
                "ar" => localizedEntity.ArContent,
                _ => localizedEntity.EnContent,//throw new NotImplementedException("Localtization not supported")
            };
        }

        public static string? MapLocalizedImage(ILocalizedImage localizedEntity, string languageKey)
        { 
            return languageKey switch
            {
                "en" => localizedEntity.EnPicture != null? $"{Config.ImageflowS3Key}{localizedEntity.EnPicture}" : null,
                "ar" => localizedEntity.ArPicture != null? $"{Config.ImageflowS3Key}{localizedEntity.ArPicture}" : null,
                _ => null,//throw new NotImplementedException("Localtization not supported")
            };
        }
        

      
    }
}
