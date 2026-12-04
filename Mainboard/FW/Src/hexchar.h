/*
 * hexchar.h
 *
 *  Created on: 5 Nov. 2024
 *      Author: Ceez
 *
 *      // functions to manipulate number into hex
 */

#ifndef SRC_HEXCHAR_H_
#define SRC_HEXCHAR_H_

#define FALSE 0
#define TRUE 1

#define ENABLE 1
#define DISABLE 0

typedef uint8_t BOOL;
typedef uint8_t UCHAR;

uint16_t ccplen(const char* start) {
   const char* end = start;
   for( ; *end != '\0'; ++end)
      ;
   return end - start;
}



UCHAR halfbyte_to_char(uint8_t halfbyte)
{
  if (halfbyte >15) return (UCHAR)48; //as '0'
  if (halfbyte <10) return (UCHAR)48 + halfbyte;
  if (halfbyte >=10) return (UCHAR)55 + halfbyte; //char(65) + halfbyte(10..15) - 10;
  return (UCHAR)48;
}

uint8_t char_to_halfbyte(UCHAR ch)
{
  if (ch >=48 && ch<=57) return ch - 48;  //as in '0'..'9' =
  if (ch >=65 && ch<=70) return ch - 55 ; //
  return 0;
}


// Convert 8bit number to hex char (as in 0xAB but without "0x")
// out_puchar = target char array
void uint8_to_HexChar2(UCHAR * out_puchar, uint8_t number8)
{
  uint8_t halfbyte_C = (number8 & 0xF0)>>4, halfbyte_D = number8 & 0x0F;
  out_puchar[0] = halfbyte_to_char(halfbyte_C);
  out_puchar[1] = halfbyte_to_char(halfbyte_D);
}

// Convert 16bit number to hex char (as in 0xABCD but without "0x")
// out_puchar = target char array
void uint16_to_HexChar4(UCHAR * out_puchar, uint16_t number16)
{
  uint8_t halfbyte_A= number16>>12, halfbyte_B = (number16>>8) & 0x0F, halfbyte_C = (number16 & 0xF0)>>4, halfbyte_D = number16 & 0x0F;
  out_puchar[0] = halfbyte_to_char(halfbyte_A);
  out_puchar[1] = halfbyte_to_char(halfbyte_B);
  out_puchar[2] = halfbyte_to_char(halfbyte_C);
  out_puchar[3] = halfbyte_to_char(halfbyte_D);
}

// Convert 32bit number to hex char (as in 0xDEADBEEF but without "0x")
// pchar = target char array
void uint32_to_HexChar8(UCHAR * out_puchar, uint32_t number32)
{
  uint8_t a = number32>>28,
          b = (number32>>24) & 0x0F,
          c = (number32>>20) & 0x0F,
          d = (number32>>16) & 0x0F,
          e = (number32>>12) & 0x0F,
          f = (number32>>8) & 0x0F,
          g = (number32>>4) & 0x0F,
          h = (number32) & 0x0F;

  out_puchar[0] = halfbyte_to_char(a);
  out_puchar[1] = halfbyte_to_char(b);
  out_puchar[2] = halfbyte_to_char(c);
  out_puchar[3] = halfbyte_to_char(d);
  out_puchar[4] = halfbyte_to_char(e);
  out_puchar[5] = halfbyte_to_char(f);
  out_puchar[6] = halfbyte_to_char(g);
  out_puchar[7] = halfbyte_to_char(h);
}


// Convert 8-byte string into uint32
// pchar = target byte array
void HexChar8_to_uint32(uint32_t * out_pnumber, UCHAR * puchar)
{
  uint8_t a = char_to_halfbyte(puchar[0]),
          b = char_to_halfbyte(puchar[1]),
          c = char_to_halfbyte(puchar[2]),
          d = char_to_halfbyte(puchar[3]),
          e = char_to_halfbyte(puchar[4]),
          f = char_to_halfbyte(puchar[5]),
          g = char_to_halfbyte(puchar[6]),
          h = char_to_halfbyte(puchar[7]);

  *out_pnumber = (uint32_t) (a<<28) | (b<<24) | (c<<20) | (d<<16) | (e<<12) | (f<<8) | (g<<4) | h;
}


// Convert 4-byte string into uint16
// pchar = target byte array
void HexChar4_to_uint16(uint16_t * out_pnumber, UCHAR * puchar)
{
  uint8_t a = char_to_halfbyte(puchar[0]),
          b = char_to_halfbyte(puchar[1]),
          c = char_to_halfbyte(puchar[2]),
          d = char_to_halfbyte(puchar[3]);
  *out_pnumber = (uint16_t) (a<<12) | (b<<8) | (c<<4) | d;
}

// Convert 2-byte string to uint8
void HexChar2_to_uint8(uint8_t * out_pnumber, UCHAR * puchar)
{
  uint8_t a = char_to_halfbyte(puchar[0]), b = char_to_halfbyte(puchar[1]);
  *out_pnumber = (uint16_t) (a<<4) | b;
}

#endif /* SRC_HEXCHAR_H_ */
