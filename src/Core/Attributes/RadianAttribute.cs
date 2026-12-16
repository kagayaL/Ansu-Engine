namespace Core.Attributes;


//для углов. Углы даны в радианах, а нужно показывать в градусах
[AttributeUsage(AttributeTargets.Property)]
public sealed class RadianAttribute : Attribute
{

}

