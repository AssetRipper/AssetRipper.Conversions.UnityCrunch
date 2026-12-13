using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_0L@GPMGHDBL@i?5?$DM?5m_size?$AA@")]
[DemangledName("\"i < m_size\"")]
[CleanName("String")]
internal static partial class String_jh2584
{
	[FixedAddressValueType]
	private static InlineArray11_SByte __value;

	public unsafe static InlineArray11_SByte* Pointer => unchecked((InlineArray11_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray11_SByte Value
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

	unsafe static String_jh2584()
	{
		Value = InlineArrayHelper.Create<InlineArray11_SByte, byte>("i < m_size\0"u8);
		PointerIndices.Register(Pointer);
	}
}
