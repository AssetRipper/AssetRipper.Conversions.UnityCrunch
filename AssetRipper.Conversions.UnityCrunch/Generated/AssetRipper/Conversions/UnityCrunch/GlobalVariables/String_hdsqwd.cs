using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BB@FLHHDBIK@t?5?$CB?$DN?5cUINT32_MAX?$AA@")]
[DemangledName("\"t != cUINT32_MAX\"")]
[CleanName("String")]
internal static partial class String_hdsqwd
{
	[FixedAddressValueType]
	private static InlineArray17_SByte __value;

	public unsafe static InlineArray17_SByte* Pointer => unchecked((InlineArray17_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray17_SByte Value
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

	unsafe static String_hdsqwd()
	{
		Value = InlineArrayHelper.Create<InlineArray17_SByte, byte>("t != cUINT32_MAX\0"u8);
		PointerIndices.Register(Pointer);
	}
}
