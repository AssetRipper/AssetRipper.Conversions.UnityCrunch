using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0CL@INIAFNGL@?$CIx?5?$DM?5cDXTBlockSize?$CJ?5?$CG?$CG?5?$CIy?5?$DM?5cDXT@")]
[DemangledName("\"(x < cDXTBlockSize) && (y < cDXT\"...")]
[CleanName("String")]
internal static partial class String_jsxkht
{
	[FixedAddressValueType]
	private static InlineArray43_SByte __value;

	public unsafe static InlineArray43_SByte* Pointer => unchecked((InlineArray43_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray43_SByte Value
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

	unsafe static String_jsxkht()
	{
		Value = InlineArrayHelper.Create<InlineArray43_SByte, byte>("(x < cDXTBlockSize) && (y < cDXTBlockSize)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
