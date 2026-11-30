#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME)
using YooAsset;

/// <summary>
/// 微信小游戏文件系统
/// </summary>
internal class WechatFileSystem : WebNetworkFileSystem
{
    private string _wxCacheRoot;

    /// <inheritdoc />
    public override FSClearCacheOperation ClearCacheAsync(FSClearCacheOptions options)
    {
        if (options.ClearMethod == ClearCacheMethods.ClearAllBundleFiles)
        {
            var operation = new WXFSClearAllBundleFilesOperation(this);
            return operation;
        }
        else if (options.ClearMethod == ClearCacheMethods.ClearUnusedBundleFiles)
        {
            var operation = new WXFSClearUnusedBundleFilesAsync(this, options.Manifest);
            return operation;
        }
        else
        {
            string error = $"Invalid clear method : {options.ClearMethod}";
            var operation = new FSClearCacheCompleteOperation(error);
            return operation;
        }
    }

    /// <inheritdoc />
    public override void OnCreate(string packageName, string packageRoot)
    {
        _wxCacheRoot = packageRoot;
        base.OnCreate(packageName, packageRoot);
    }

    internal string GetWXCacheRoot()
    {
        return _wxCacheRoot;
    }
}
#endif
