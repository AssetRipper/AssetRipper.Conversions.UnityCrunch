using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0N@OGENALEG@value?5?$DM?$DN?50xF?$AA@")]
[DemangledName("\"value <= 0xF\"")]
[CleanName("String")]
internal static partial class String_sg8vgw
{
	[FixedAddressValueType]
	private static InlineArray13_SByte __value;

	public unsafe static InlineArray13_SByte* Pointer => unchecked((InlineArray13_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray13_SByte Value
	{
		get
		{
			return __value;
		}
		set
		{
			__value = value;
		}
	}

	unsafe static String_sg8vgw()
	{
		Value = InlineArrayHelper.Create<InlineArray13_SByte, byte>("value <= 0xF\0"u8);
		PointerIndices.Register(Pointer);
	}
}
