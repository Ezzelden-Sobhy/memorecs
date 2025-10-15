using AutoMapper;
using System.Reflection.Metadata.Ecma335;

namespace Application.AutoMapper.Localization
{
    public static class MapperExtension
    {
        public static ReturnType LocalizedMap<T, ReturnType>(this IMapper mapper, T source, string Language)
        {
            return mapper.Map<T, ReturnType>(source, ctx => ctx.Items.Add("language", Language));
        }
    }
}
