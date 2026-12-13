using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BD@COLBNJCC@crnd_free?3?5bad?5ptr?$AA@")]
[DemangledName("\"crnd_free: bad ptr\"")]
[CleanName("String")]
internal static partial class String_6fnra8
{
	[FixedAddressValueType]
	private static InlineArray19_SByte __value;

	public unsafe static InlineArray19_SByte* Pointer => unchecked((InlineArray19_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray19_SByte Value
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

	unsafe static String_6fnra8()
	{
		Value = InlineArrayHelper.Create<InlineArray19_SByte, byte>("crnd_free: bad ptr\0"u8);
		PointerIndices.Register(Pointer);
	}
}
