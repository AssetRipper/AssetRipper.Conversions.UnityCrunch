using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BG@KKLOAKHB@crnd_realloc?3?5bad?5ptr?$AA@")]
[DemangledName("\"crnd_realloc: bad ptr\"")]
[CleanName("String")]
internal static partial class String_f3peyu
{
	[FixedAddressValueType]
	private static InlineArray22_SByte __value;

	public unsafe static InlineArray22_SByte* Pointer => unchecked((InlineArray22_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray22_SByte Value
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

	unsafe static String_f3peyu()
	{
		Value = InlineArrayHelper.Create<InlineArray22_SByte, byte>("crnd_realloc: bad ptr\0"u8);
		PointerIndices.Register(Pointer);
	}
}
