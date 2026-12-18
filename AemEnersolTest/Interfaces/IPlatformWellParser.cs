using AemEnersolTest.Models.Dtos;

namespace AemEnersolTest.Interfaces
{
    public interface IPlatformWellParser
    {
        List<DTOPlatform> Parse(string json);
    }
}
