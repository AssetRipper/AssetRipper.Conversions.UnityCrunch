using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BN@MHDEPPEE@?$CIlo?5?$DM?$DN?50xFF?$CJ?5?$CG?$CG?5?$CIhi?5?$DM?$DN?50xFF?$CJ?$AA@")]
[DemangledName("\"(lo <= 0xFF) && (hi <= 0xFF)\"")]
[CleanName("String")]
internal static partial class String_57w95k
{
	[FixedAddressValueType]
	private static InlineArray29_SByte __value;

	public unsafe static InlineArray29_SByte* Pointer => unchecked((InlineArray29_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray29_SByte Value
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

	unsafe static String_57w95k()
	{
		Value = InlineArrayHelper.Create<InlineArray29_SByte, byte>("(lo <= 0xFF) && (hi <= 0xFF)\0"u8);
		PointerIndices.Register(Pointer);
	}
}
