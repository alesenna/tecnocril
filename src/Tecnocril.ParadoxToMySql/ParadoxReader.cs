using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TecnocrilMigrador
{
    public class ParadoxFieldDef
    {
        public string Name { get; set; }
        public byte TypeCode { get; set; }
        public byte Size { get; set; }
        public int OffsetInRecord { get; set; }
    }

    public class ParadoxTableInfo
    {
        public string FilePath { get; set; }
        public int RecordSize { get; set; }
        public int HeaderSize { get; set; }
        public int BlockSize { get; set; }
        public int RecordCount { get; set; }
        public int FirstBlock { get; set; }
        public int NumFields { get; set; }
        public int KeyFields { get; set; }
        public byte Version { get; set; }
        public List<ParadoxFieldDef> Fields { get; } = new List<ParadoxFieldDef>();
    }

    /// <summary>
    /// Leitor binario nativo de tabelas Paradox 4/5/7 (.DB + .MB) sem dependencia de BDE ou ODBC 32-bit.
    /// </summary>
    public static class ParadoxReader
    {
        private static readonly Encoding Win1252 = Encoding.GetEncoding(1252);

        public static ParadoxTableInfo ReadHeader(byte[] data, string path)
        {
            if (data == null || data.Length < 0x58)
                throw new InvalidDataException("Arquivo Paradox invalido ou truncado: " + path);

            var info = new ParadoxTableInfo
            {
                FilePath = path,
                RecordSize = BitConverter.ToUInt16(data, 0x00),
                HeaderSize = BitConverter.ToUInt16(data, 0x02),
                BlockSize = data[0x05] * 1024,
                RecordCount = BitConverter.ToInt32(data, 0x06),
                FirstBlock = BitConverter.ToUInt16(data, 0x0E),
                NumFields = BitConverter.ToUInt16(data, 0x21),
                KeyFields = BitConverter.ToUInt16(data, 0x23),
                Version = data[0x39]
            };

            int fieldInfoStart = info.Version >= 5 ? 0x78 : 0x58;
            int tblNameLen = info.Version >= 12 ? 261 : 79;
            int namePos = fieldInfoStart + (info.NumFields * 2) + 4 + (info.NumFields * 4) + tblNameLen;

            int recOffset = 0;
            for (int i = 0; i < info.NumFields; i++)
            {
                byte fType = data[fieldInfoStart + i * 2];
                byte fSize = data[fieldInfoStart + i * 2 + 1];

                int start = namePos;
                while (namePos < info.HeaderSize && namePos < data.Length && data[namePos] != 0)
                    namePos++;

                string fName = Win1252.GetString(data, start, namePos - start);
                namePos++;

                info.Fields.Add(new ParadoxFieldDef
                {
                    Name = fName,
                    TypeCode = fType,
                    Size = fSize,
                    OffsetInRecord = recOffset
                });
                recOffset += fSize;
            }

            return info;
        }

        public static IEnumerable<Dictionary<string, object>> ReadRows(string dbPath, Action<string> onWarning = null)
        {
            byte[] data = File.ReadAllBytes(dbPath);
            var info = ReadHeader(data, dbPath);

            if (info.RecordCount <= 0 || info.FirstBlock == 0)
                yield break;

            string mbPath = Path.ChangeExtension(dbPath, ".MB");
            byte[] mbData = File.Exists(mbPath) ? File.ReadAllBytes(mbPath) : null;

            int curBlock = info.FirstBlock;
            var visited = new HashSet<int>();
            int rowIndex = 0;

            while (curBlock > 0 && !visited.Contains(curBlock))
            {
                visited.Add(curBlock);
                int bOff = info.HeaderSize + (curBlock - 1) * info.BlockSize;
                if (bOff + 6 > data.Length) break;

                int nextBlock = BitConverter.ToUInt16(data, bOff);
                short addDataSize = BitConverter.ToInt16(data, bOff + 4);

                if (addDataSize >= 0)
                {
                    int nRecs = (addDataSize / info.RecordSize) + 1;
                    for (int r = 0; r < nRecs; r++)
                    {
                        int rOff = bOff + 6 + r * info.RecordSize;
                        if (rOff + info.RecordSize > data.Length) break;

                        var row = new Dictionary<string, object>(info.NumFields, StringComparer.OrdinalIgnoreCase);
                        foreach (var f in info.Fields)
                        {
                            object val = DecodeField(data, rOff + f.OffsetInRecord, f, mbData, rowIndex, onWarning);
                            row[f.Name] = val;
                        }
                        rowIndex++;
                        yield return row;
                    }
                }

                curBlock = nextBlock;
            }
        }

        private static object DecodeField(byte[] data, int off, ParadoxFieldDef f, byte[] mb, int rowIndex, Action<string> onWarning)
        {
            int sz = f.Size;
            switch (f.TypeCode)
            {
                case 0x01: // Alpha
                {
                    int end = off;
                    int limit = off + sz;
                    while (end < limit && data[end] != 0) end++;
                    if (end == off) return null;
                    string s = Win1252.GetString(data, off, end - off);
                    return s.Length == 0 ? null : s;
                }

                case 0x02: // Date (days since 0001-01-01)
                {
                    int? days = ReadInt32(data, off);
                    if (!days.HasValue || days.Value <= 0) return null;
                    try
                    {
                        var dt = new DateTime(1, 1, 1).AddDays(days.Value - 1);
                        if (dt.Year < 1900 || dt.Year > 2100)
                        {
                            onWarning?.Invoke($"Row {rowIndex} [{f.Name}]: Data fora de faixa ({dt:yyyy-MM-dd}) convertida para NULL.");
                            return null;
                        }
                        return dt;
                    }
                    catch
                    {
                        onWarning?.Invoke($"Row {rowIndex} [{f.Name}]: Data invalida (days={days.Value}) convertida para NULL.");
                        return null;
                    }
                }

                case 0x03: // ShortInt
                    return ReadInt16(data, off);

                case 0x04: // LongInt
                case 0x16: // AutoInc
                    return ReadInt32(data, off);

                case 0x05: // Currency
                case 0x06: // Number (IEEE 754 double)
                {
                    double? d = ReadDouble(data, off);
                    if (!d.HasValue || double.IsNaN(d.Value) || double.IsInfinity(d.Value))
                        return null;
                    return d.Value;
                }

                case 0x09: // Logical
                {
                    byte b = data[off];
                    if (b == 0x00) return null;
                    return b == 0x81 ? (byte)1 : (byte)0;
                }

                case 0x0C: // MemoBlob
                case 0x0E: // FmtMemoBlob
                    return ReadMemoText(data, off, sz, mb);

                case 0x0D: // BinaryBlob
                case 0x0F: // OLE
                case 0x10: // Graphic
                    return ReadBlobBytes(data, off, sz, mb);

                case 0x14: // Time (ms since midnight)
                {
                    int? ms = ReadInt32(data, off);
                    if (!ms.HasValue || ms.Value < 0) return null;
                    if (ms.Value >= 86400000)
                    {
                        // Clamp to 23:59:59 or convert modulo if > 24h
                        return TimeSpan.FromMilliseconds(Math.Min(ms.Value, 86399999));
                    }
                    return TimeSpan.FromMilliseconds(ms.Value);
                }

                case 0x15: // Timestamp (ms since 0001-01-01 as Paradox double)
                {
                    double? ms = ReadDouble(data, off);
                    if (!ms.HasValue || double.IsNaN(ms.Value) || double.IsInfinity(ms.Value) || ms.Value <= 0)
                        return null;
                    try
                    {
                        var dt = new DateTime(1, 1, 1).AddMilliseconds(ms.Value - 86400000.0);
                        if (dt.Year < 1900 || dt.Year > 2100) return null;
                        return dt;
                    }
                    catch
                    {
                        return null;
                    }
                }

                default:
                    return null;
            }
        }

        private static short? ReadInt16(byte[] buf, int off)
        {
            if (buf[off] == 0 && buf[off + 1] == 0) return null;
            byte[] b = new byte[2];
            b[0] = (byte)(buf[off] ^ 0x80);
            b[1] = buf[off + 1];
            Array.Reverse(b);
            return BitConverter.ToInt16(b, 0);
        }

        private static int? ReadInt32(byte[] buf, int off)
        {
            if (buf[off] == 0 && buf[off + 1] == 0 && buf[off + 2] == 0 && buf[off + 3] == 0) return null;
            byte[] b = new byte[4];
            Buffer.BlockCopy(buf, off, b, 0, 4);
            b[0] ^= 0x80;
            Array.Reverse(b);
            return BitConverter.ToInt32(b, 0);
        }

        private static double? ReadDouble(byte[] buf, int off)
        {
            bool allZero = true;
            for (int i = 0; i < 8; i++)
                if (buf[off + i] != 0) { allZero = false; break; }
            if (allZero) return null;

            byte[] b = new byte[8];
            Buffer.BlockCopy(buf, off, b, 0, 8);
            if ((b[0] & 0x80) != 0)
                b[0] &= 0x7F;
            else
                for (int i = 0; i < 8; i++) b[i] = (byte)~b[i];

            Array.Reverse(b);
            return BitConverter.ToDouble(b, 0);
        }

        private static byte[] ReadBlobBytes(byte[] recBuf, int off, int sz, byte[] mb)
        {
            if (sz < 10) return null;
            int leaderLen = sz - 10;
            int ptrOff = off + leaderLen;

            uint offAndIdx = BitConverter.ToUInt32(recBuf, ptrOff);
            uint blobLen = BitConverter.ToUInt32(recBuf, ptrOff + 4);

            if (blobLen > 0 && mb != null && offAndIdx != 0)
            {
                uint blockOff = offAndIdx & 0xFFFFFF00u;
                byte subIdx = (byte)(offAndIdx & 0xFFu);

                if (subIdx == 0xFF)
                {
                    // Type 2: Single-block blob (9-byte header)
                    long start = (long)blockOff + 9;
                    if (start >= 0 && start + blobLen <= mb.Length)
                    {
                        byte[] res = new byte[blobLen];
                        Buffer.BlockCopy(mb, (int)start, res, 0, (int)blobLen);
                        return res;
                    }
                }
                else
                {
                    // Type 3: Sub-allocated 4KB block (12-byte header + 64 x 5-byte pointer table)
                    long entryOff = (long)blockOff + 12 + (subIdx * 5);
                    if (entryOff >= 0 && entryOff + 5 <= mb.Length)
                    {
                        int dataUnits = mb[entryOff];
                        long start = (long)blockOff + (dataUnits * 16L);
                        if (dataUnits > 0 && start >= 0 && start + blobLen <= mb.Length)
                        {
                            byte[] res = new byte[blobLen];
                            Buffer.BlockCopy(mb, (int)start, res, 0, (int)blobLen);
                            return res;
                        }
                    }
                }
            }

            if (leaderLen > 0)
            {
                int end = off;
                while (end < off + leaderLen && recBuf[end] != 0) end++;
                if (end > off)
                {
                    byte[] res = new byte[end - off];
                    Buffer.BlockCopy(recBuf, off, res, 0, end - off);
                    return res;
                }
            }

            return null;
        }

        private static string ReadMemoText(byte[] recBuf, int off, int sz, byte[] mb)
        {
            byte[] bytes = ReadBlobBytes(recBuf, off, sz, mb);
            if (bytes == null || bytes.Length == 0) return null;
            int len = bytes.Length;
            while (len > 0 && bytes[len - 1] == 0) len--;
            if (len == 0) return null;
            return Win1252.GetString(bytes, 0, len);
        }
    }
}
