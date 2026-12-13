using System.Runtime.CompilerServices;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.InlineArrays;

namespace AssetRipper.Conversions.UnityCrunch.GlobalVariables;

[MangledName("??_C@_05LAPONLG@false?$AA@")]
[DemangledName("\"false\"")]
[CleanName("String")]
internal static partial class String_ak4am9
{
	[FixedAddressValueType]
	private static InlineArray6_SByte __value;

	public unsafe static InlineArray6_SByte* Pointer => unchecked((InlineArray6_SByte*)Unsafe.AsPointer(ref __value));

	public static InlineArray6_SByte Value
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

	unsafe static String_ak4am9()
	{
		Value = InlineArrayHelper.Create<InlineArray6_SByte, byte>("false\0"u8);
		PointerIndices.Register(Pointer);
	}
}
