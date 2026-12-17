using Bulleteo.Domain.Contracts;

namespace Bulleteo.Domain.Model.ValueObjects;

public record WMOCode(int Value) : AbstractValueObject<int>(Value)
{
    private static readonly Dictionary<int, string> ImageKeys = new()
    {
        { 0, "soleil" },
        { 1, "soleil" },
        { 2, "ciel" },
        { 3, "ciel" },
        { 45, "ciel" },
        { 51, "pluie" },
        { 53, "pluie" },
        { 55, "pluie" },
        { 61, "pluie" },
        { 63, "pluie" },
        { 65, "pluie" },
        { 80, "pluie" },
        { 81, "pluie" },
        { 71, "neige" },
        { 73, "neige" },
        { 75, "neige" },
        { 77, "neige" },
        { 85, "neige" },
        { 86, "neige" },
        { 48, "verglas" },
        { 56, "verglas" },
        { 57, "verglas" },
        { 66, "verglas" },
        { 67, "verglas" },
        { 82, "tempete" },
        { 95, "tempete" },
        { 96, "tempete" },
        { 97, "tempete" },
        { 99, "tempete" }
    };

    private static readonly Dictionary<int, string> Descriptions = new()
    {
        { 0, "Ciel dégagé" },
        { 1, "Principalement dégagé" },
        { 2, "Partiellement nuageux" },
        { 3, "Couvert" },
        { 45, "Brouillard" },
        { 51, "Bruine légère" },
        { 53, "Bruine modérée" },
        { 55, "Bruine dense" },
        { 61, "Pluie légère" },
        { 63, "Pluie modérée" },
        { 65, "Pluie forte" },
        { 80, "Averses de pluie légères" },
        { 81, "Averses de pluie modérées" },
        { 71, "Chutes de neige légères" },
        { 73, "Chutes de neige modérées" },
        { 75, "Chutes de neige fortes" },
        { 77, "Grains de neige" },
        { 85, "Averses de neige légères" },
        { 86, "Averses de neige fortes" },
        { 48, "Brouillard givrant" },
        { 56, "Bruine verglaçante légère" },
        { 57, "Bruine verglaçante dense" },
        { 66, "Pluie verglaçante légère" },
        { 67, "Pluie verglaçante forte" },
        { 82, "Averses de pluie violentes" },
        { 95, "Orage" },
        { 96, "Orage avec grêle légère" },
        { 97, "Orage violent" },
        { 99, "Orage avec grêle forte" }
    };

    public string ImageKey => ImageKeys[Value];
    public string Description => Descriptions[Value];

    protected override int Sanitize(int raw)
    {
        if (!Descriptions.ContainsKey(raw))
            throw new ArgumentException("Code WMO inconnu");

        return raw;
    }

    public override string ToString() => Description;
}
