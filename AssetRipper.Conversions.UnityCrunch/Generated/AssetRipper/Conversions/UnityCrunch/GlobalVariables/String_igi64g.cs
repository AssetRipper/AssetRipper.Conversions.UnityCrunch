using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BL@ILGLACHG@m_bit_count?5?$DM?$DN?5cBitBufSize?$AA@")]
[DemangledName("\"m_bit_count <= cBitBufSize\"")]
[CleanName("String")]
internal static partial class String_igi64g
{
	[FixedAddressValueType]
	private static InlineArray27_SByte __value;

	public unsafe static InlineArray27_SByte* Pointer => unchecked((InlineArray27_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray27_SByte Value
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

	unsafe static String_igi64g()
	{
		Value = InlineArrayHelper.Create<InlineArray27_SByte, byte>("m_bit_count <= cBitBufSize\0"u8);
		PointerIndices.Register(Pointer);
	}
}
