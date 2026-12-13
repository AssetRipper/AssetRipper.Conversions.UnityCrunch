using AssetRipper.Conversions.UnityCrunch.GlobalVariables;
using AssetRipper.Conversions.UnityCrunch.Helpers;
using AssetRipper.Conversions.UnityCrunch.Structures;

namespace AssetRipper.Conversions.UnityCrunch.GlobalFunctions;

[MangledName("?decode@symbol_codec@crnd@@QEAAIAEBVstatic_huffman_data_model@2@@Z")]
[DemangledName("public: unsigned int __cdecl crnd::symbol_codec::decode(class crnd::static_huffman_data_model const &)")]
internal static partial class decode
{
	[return: NativeType("unsigned int")]
	public unsafe static int Invoke(void* @this, [NativeType("class crnd::static_huffman_data_model const &")] void* model)
	{
		unchecked
		{
			void* pDecode_tables = ((crnd_static_huffman_data_model*)model)->m_pDecode_tables;
			if (((crnd_symbol_codec*)@this)->m_bit_count < 24)
			{
				if (((crnd_symbol_codec*)@this)->m_bit_count < 16)
				{
					int num = 0;
					int num2 = 0;
					void* ptr = ((crnd_symbol_codec*)@this)->m_pDecode_buf_next;
					if (ptr < ((crnd_symbol_codec*)@this)->m_pDecode_buf_end)
					{
						void* ptr2 = ptr;
						ptr = (byte*)ptr2 + 1;
						num = (byte)(*(sbyte*)ptr2);
					}
					if (ptr < ((crnd_symbol_codec*)@this)->m_pDecode_buf_end)
					{
						void* ptr3 = ptr;
						ptr = (byte*)ptr3 + 1;
						num2 = (byte)(*(sbyte*)ptr3);
					}
					((crnd_symbol_codec*)@this)->m_pDecode_buf_next = ptr;
					((crnd_symbol_codec*)@this)->m_bit_count += 16;
					int num3 = (num << 8) | num2;
					int bit_count = ((crnd_symbol_codec*)@this)->m_bit_count;
					((crnd_symbol_codec*)@this)->m_bit_buf |= num3 << 32 - bit_count;
				}
				else
				{
					int num4;
					if (((crnd_symbol_codec*)@this)->m_pDecode_buf_next < ((crnd_symbol_codec*)@this)->m_pDecode_buf_end)
					{
						void** pDecode_buf_next = &((crnd_symbol_codec*)@this)->m_pDecode_buf_next;
						void* ptr4 = *pDecode_buf_next;
						*pDecode_buf_next = (byte*)ptr4 + 1;
						num4 = (byte)(*(sbyte*)ptr4);
					}
					else
					{
						num4 = 0;
					}
					int num5 = num4;
					((crnd_symbol_codec*)@this)->m_bit_count += 8;
					int bit_count2 = ((crnd_symbol_codec*)@this)->m_bit_count;
					((crnd_symbol_codec*)@this)->m_bit_buf |= num5 << 32 - bit_count2;
				}
			}
			int num6 = (((crnd_symbol_codec*)@this)->m_bit_buf >>> 16) + 1;
			int num8;
			int i;
			if ((uint)num6 <= (uint)((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_table_max_code)
			{
				int num7 = ((int*)((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_lookup)[(uint)(((crnd_symbol_codec*)@this)->m_bit_buf >>> 32 - ((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_table_bits)];
				if (num7 == -1)
				{
					crnd_assert.Invoke(String_hdsqwd.Pointer, String_vvx8bt.Pointer, 2691);
				}
				num8 = num7 & 0xFFFF;
				i = num7 >>> 16;
				if ((byte)(*(sbyte*)vector_unsigned_char_Operator_btiznu.Invoke(&((crnd_static_huffman_data_model*)model)->m_code_sizes, num8)) != i)
				{
					crnd_assert.Invoke(String_8pbqr2.Pointer, String_vvx8bt.Pointer, 2695);
				}
			}
			else
			{
				for (i = ((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_decode_start_code_size; (uint)num6 > (uint)((int*)(&((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_max_codes))[(uint)(i - 1)]; i++)
				{
				}
				int num9 = ((int*)(&((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_val_ptrs))[(uint)(i - 1)] + (((crnd_symbol_codec*)@this)->m_bit_buf >>> 32 - i);
				if ((uint)num9 >= (uint)((crnd_static_huffman_data_model*)model)->m_total_syms)
				{
					crnd_assert.Invoke(String_m5q5qr.Pointer, String_vvx8bt.Pointer, 2709);
					return 0;
				}
				num8 = (ushort)((short*)((crnd_prefix_coding_decoder_tables*)pDecode_tables)->m_sorted_symbol_order)[num9];
			}
			((crnd_symbol_codec*)@this)->m_bit_buf <<= i;
			((crnd_symbol_codec*)@this)->m_bit_count -= i;
			return num8;
		}
	}
}
