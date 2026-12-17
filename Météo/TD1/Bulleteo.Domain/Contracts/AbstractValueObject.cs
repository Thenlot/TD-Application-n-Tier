namespace Bulleteo.Domain.Contracts;

public abstract record AbstractValueObject<TValue> where TValue : struct
{
    public TValue Value { get; }

    protected abstract TValue Sanitize(TValue raw);

    public AbstractValueObject(TValue value) => Value = Sanitize(value);

    // Opérateur implicite pour récupérer la valeur (ex: (T)baseValue = (AbstractValueObject<T>)valueObject)
    public static implicit operator TValue(AbstractValueObject<TValue> valueObject) => valueObject.Value;

    // Opérateur d'égalité pour comparaison (ex: (AbstractValueObject<T>)valueObject == (T)baseValue)
    public static bool operator ==(AbstractValueObject<TValue> left, TValue right) => left.Value.Equals(right);
    public static bool operator ==(TValue left, AbstractValueObject<TValue> right) => left.Equals(right.Value);
    public static bool operator !=(AbstractValueObject<TValue> left, TValue right) => !(left == right);
    public static bool operator !=(TValue left, AbstractValueObject<TValue> right) => !(left == right);

    public override string ToString() => Value.ToString() ?? string.Empty;
}
