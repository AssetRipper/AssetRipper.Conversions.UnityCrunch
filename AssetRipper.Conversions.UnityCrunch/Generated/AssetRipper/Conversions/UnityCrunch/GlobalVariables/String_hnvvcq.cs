using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0BF@OMHJAMGG@m_size?5?$DM?$DN?5m_capacity?$AA@")]
[DemangledName("\"m_size <= m_capacity\"")]
[CleanName("String")]
internal static partial class String_hnvvcq
{
	[FixedAddressValueType]
	private static InlineArray21_SByte __value;

	public unsafe static InlineArray21_SByte* Pointer => unchecked((InlineArray21_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray21_SByte Value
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

	unsafe static String_hnvvcq()
	{
		Value = InlineArrayHelper.Create<InlineArray21_SByte, byte>("m_size <= m_capacity\0"u8);
		PointerIndices.Register(Pointer);
	}
}
