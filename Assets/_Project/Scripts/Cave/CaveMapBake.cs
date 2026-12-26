using System.IO;
using System.IO.Compression;
using System.Text;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace CaveEscape
{
    /// <summary>
    /// 동굴 지형(블록이 있는 칸과 빈칸)을 미리 만들어 파일로 저장하고, 실행할 때 그 파일을 불러온다.
    /// 파일은 Assets/_Project/Resources/CaveMap.bytes 이고, 메뉴 Tools > Cave Escape > 동굴 맵 > 지형 굽기로 만든다.
    /// 파일이 없거나 설계(CaveLayout)와 맞지 않으면 예전처럼 실행할 때 새로 만든다.
    /// </summary>
    public static class CaveMapBake
    {
        public const string ResourceName = "CaveMap";
        const int Magic = 0x4D564143; // 'CAVM'
        const int Version = 1;

        /// <summary>격자를 압축해서 파일 내용으로 만든다.</summary>
        public static byte[] Encode(NativeArray<byte> cells, int3 dim, float cell)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
                {
                    writer.Write(Magic);
                    writer.Write(Version);
                    writer.Write(CaveLayout.Signature());
                    writer.Write(dim.x);
                    writer.Write(dim.y);
                    writer.Write(dim.z);
                    writer.Write(cell);
                }

                byte[] raw = cells.ToArray();
                using (var zip = new GZipStream(stream, System.IO.Compression.CompressionLevel.Optimal, true))
                    zip.Write(raw, 0, raw.Length);
                return stream.ToArray();
            }
        }

        /// <summary>미리 만든 지형을 grid에 채운다. 파일이 없거나 맞지 않으면 false.</summary>
        public static bool TryLoad(NativeArray<byte> grid, int3 dim, float cell)
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourceName);
            if (asset == null) return false;

            try
            {
                byte[] data = asset.bytes;
                using (var stream = new MemoryStream(data))
                using (var reader = new BinaryReader(stream, Encoding.UTF8, true))
                {
                    if (reader.ReadInt32() != Magic || reader.ReadInt32() != Version)
                    {
                        Debug.LogWarning("미리 만든 동굴 지형 파일 형식이 맞지 않아 새로 만듭니다.");
                        return false;
                    }

                    int signature = reader.ReadInt32();
                    var bakedDim = new int3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
                    float bakedCell = reader.ReadSingle();
                    if (signature != CaveLayout.Signature() || !bakedDim.Equals(dim) || math.abs(bakedCell - cell) > 1e-4f)
                    {
                        Debug.LogWarning("미리 만든 동굴 지형이 지금 설계와 달라 새로 만듭니다. Tools > Cave Escape > 동굴 맵 > 지형 굽기를 다시 실행해 주세요.");
                        return false;
                    }

                    int length = dim.x * dim.y * dim.z;
                    if (grid.Length != length) return false;

                    var buffer = new byte[length];
                    using (var zip = new GZipStream(stream, CompressionMode.Decompress))
                    {
                        int read = 0, n;
                        while (read < length && (n = zip.Read(buffer, read, length - read)) > 0) read += n;
                        if (read != length) return false;
                    }

                    grid.CopyFrom(buffer);
                    Debug.Log("동굴 지형: 미리 만든 파일을 불러왔습니다.");
                    return true;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("미리 만든 동굴 지형을 읽지 못해 새로 만듭니다: " + e.Message);
                return false;
            }
            finally
            {
                Resources.UnloadAsset(asset);
            }
        }
    }
}
