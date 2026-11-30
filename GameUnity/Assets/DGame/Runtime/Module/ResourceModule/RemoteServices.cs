using System.IO;
using System;
using System.Collections.Generic;
using YooAsset;

namespace DGame
{
    /// <summary>
    /// 远端资源地址查询服务类
    /// </summary>
    public class RemoteServices : IRemoteService
    {
        private readonly string m_defaultHostServer;
        private readonly string m_fallbackHostServer;

        public RemoteServices(string defaultHostServer, string fallbackHostServer)
        {
            m_defaultHostServer = defaultHostServer;
            m_fallbackHostServer = fallbackHostServer;
        }

        public IReadOnlyList<string> GetRemoteUrls(string fileName)
        {
            return new[]
            {
                $"{m_defaultHostServer}/{fileName}",
                $"{m_fallbackHostServer}/{fileName}"
            };
        }
    }

    /// <summary>
    /// 文件流加密方式
    /// <remarks>使用异或加密对文件内容进行加密处理的加密方式</remarks>
    /// </summary>
    public class FileStreamEncryption : IBundleEncryptor
    {
        public BundleEncryptResult Encrypt(BundleEncryptArgs args)
        {
            // 将整个文件读取为字节数组
            var fileData = File.ReadAllBytes(args.FilePath);
            // 对文件的每个字节与 BundleStream.KEY（一个常量密钥）进行异或操作
            for (int i = 0; i < fileData.Length; i++)
            {
                fileData[i] ^= BundleStream.KEY;
            }

            return new BundleEncryptResult(true, fileData);
        }
    }

    /// <summary>
    /// 文件流解密方式
    /// <remarks>通过解密流实现流式加载，流由 YooAsset 负责释放</remarks>
    /// </summary>
    public class FileStreamDecryption : IBundleStreamDecryptor
    {
        /// <summary>
        /// 创建解密读取流，读取时实时进行异或解密
        /// </summary>
        public Stream CreateDecryptionStream(BundleDecryptArgs args)
        {
            return new BundleStream(args.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        /// <summary>
        /// 流式读取的建议缓冲区大小
        /// </summary>
        public int GetBufferSize(BundleDecryptArgs args)
        {
            return 1024;
        }
    }

    /// <summary>
    /// 文件偏移加密
    /// <remarks>通过在文件开头添加偏移量来隐藏真实文件内容的加密方式</remarks>
    /// </summary>
    public class FileOffsetEncryption : IBundleEncryptor
    {
        /// <summary>
        /// 偏移量：原始数据前添加的空字节数
        /// </summary>
        private const int Offset = 32;

        public BundleEncryptResult Encrypt(BundleEncryptArgs args)
        {
            // 读取原始文件的全部字节数据到内存中
            byte[] fileData = File.ReadAllBytes(args.FilePath);
            // 创建新的字节数组，前 offset 字节保持默认值(0)，原始数据从 offset 位置开始存放
            var encryptData = new byte[fileData.Length + Offset];
            Buffer.BlockCopy(fileData, 0, encryptData, Offset, fileData.Length);
            return new BundleEncryptResult(true, encryptData);
        }
    }

    /// <summary>
    /// 文件偏移解密
    /// <remarks>YooAsset 使用 LoadFromFile 按偏移量直接加载</remarks>
    /// </summary>
    public class FileOffsetDecryption : IBundleOffsetDecryptor
    {
        public long GetFileOffset(BundleDecryptArgs args)
        {
            return 32;
        }
    }

    #region WebDecryptionServices

    /// <summary>
    /// Web 资源文件偏移解密（内存模式）
    /// </summary>
    public class FileOffsetWebDecryption : IBundleMemoryDecryptor
    {
        private const int Offset = 32;

        public byte[] GetDecryptedData(BundleDecryptArgs args)
        {
            byte[] fileData = args.FileData ?? File.ReadAllBytes(args.FilePath);
            var decryptedData = new byte[fileData.Length - Offset];
            Buffer.BlockCopy(fileData, Offset, decryptedData, 0, decryptedData.Length);
            return decryptedData;
        }
    }

    /// <summary>
    /// Web 资源文件流解密（内存模式，异或解密）
    /// </summary>
    public class FileStreamWebDecryption : IBundleMemoryDecryptor
    {
        public byte[] GetDecryptedData(BundleDecryptArgs args)
        {
            byte[] fileData = args.FileData ?? File.ReadAllBytes(args.FilePath);
            for (int i = 0; i < fileData.Length; i++)
            {
                fileData[i] ^= BundleStream.KEY;
            }

            return fileData;
        }
    }

    #endregion
}

/// <summary>
/// 资源文件解密流
/// <remarks>继承自FileStream，在读取文件时实时进行异或解密操作</remarks>
/// </summary>
public class BundleStream : FileStream
{
    /// <summary>
    /// 解密密钥常量
    /// 使用异或运算进行加解密，值为64 (二进制: 01000000)
    /// 异或特性：A ^ KEY ^ KEY = A，即用同一个密钥加密和解密
    /// </summary>
    public const byte KEY = 64;

    /// <summary>
    /// 构造函数 - 支持完整文件流参数
    /// </summary>
    public BundleStream(string path, FileMode mode, FileAccess access, FileShare share) : base(path, mode, access,
        share)
    {
    }

    /// <summary>
    /// 构造函数 - 只支持路径和打开模式
    /// </summary>
    public BundleStream(string path, FileMode mode) : base(path, mode)
    {
    }

    /// <summary>
    /// 重写Read方法 - 核心解密逻辑
    /// <remarks>在读取文件数据后，对读取到的字节进行异或解密</remarks>
    /// </summary>
    public override int Read(byte[] array, int offset, int count)
    {
        // 调用基类的Read方法从文件中读取原始（加密）数据
        var index = base.Read(array, offset, count);
        // 对实际读取到的数据执行异或解密
        for (int i = offset; i < offset + index; i++)
        {
            array[i] ^= KEY;
        }

        return index;
    }
}
