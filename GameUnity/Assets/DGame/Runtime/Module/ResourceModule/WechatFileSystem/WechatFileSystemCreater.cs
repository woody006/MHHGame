#if UNITY_WEBGL && (WEIXINMINIGAME || UNITY_WECHATMINIGAME)
using YooAsset;
using WeChatWASM;

public static class WechatFileSystemCreater
{
    private static string DefaultWXCacheRoot => $"{WX.env.USER_DATA_PATH}/__GAME_FILE_CACHE";

    public static FileSystemParameters CreateFileSystemParameters(IRemoteService remoteService)
    {
        var fileSystemParams = CreateFileSystemParameters(DefaultWXCacheRoot, remoteService, null, null);
        return fileSystemParams;
    }
    public static FileSystemParameters CreateFileSystemParameters(IRemoteService remoteService, IBundleDecryptor assetBundleDecryptor)
    {
        var fileSystemParams = CreateFileSystemParameters(DefaultWXCacheRoot, remoteService, assetBundleDecryptor, null);
        return fileSystemParams;
    }
    public static FileSystemParameters CreateFileSystemParameters(IRemoteService remoteService, IBundleDecryptor assetBundleDecryptor, IBundleDecryptor rawBundleDecryptor)
    {
        var fileSystemParams = CreateFileSystemParameters(DefaultWXCacheRoot, remoteService, assetBundleDecryptor, rawBundleDecryptor);
        return fileSystemParams;
    }
    public static FileSystemParameters CreateFileSystemParameters(string packageRoot, IRemoteService remoteService)
    {
        var fileSystemParams = CreateFileSystemParameters(packageRoot, remoteService, null, null);
        return fileSystemParams;
    }
    public static FileSystemParameters CreateFileSystemParameters(string packageRoot, IRemoteService remoteService, IBundleDecryptor assetBundleDecryptor)
    {
        var fileSystemParams = CreateFileSystemParameters(packageRoot, remoteService, assetBundleDecryptor, null);
        return fileSystemParams;
    }
    public static FileSystemParameters CreateFileSystemParameters(string packageRoot, IRemoteService remoteService, IBundleDecryptor assetBundleDecryptor, IBundleDecryptor rawBundleDecryptor, UnityWebRequestCreator webRequestCreator = null)
    {
        string fileSystemClass = $"{nameof(WechatFileSystem)},DGame.Runtime";
        var fileSystemParams = new FileSystemParameters(fileSystemClass, packageRoot);
        fileSystemParams.AddParameter(EFileSystemParameter.RemoteService, remoteService);
        fileSystemParams.AddParameter(EFileSystemParameter.DisableUnityWebCache, true);
        fileSystemParams.AddParameter(EFileSystemParameter.WebPlatformStrategy, new WechatPlatformStrategy());
        fileSystemParams.AddParameter(EFileSystemParameter.WebPreloadStrategy, new WechatPreloadStrategy(webRequestCreator));

        if (webRequestCreator != null)
            fileSystemParams.AddParameter(EFileSystemParameter.UnityWebRequestCreator, webRequestCreator);

        if (assetBundleDecryptor != null)
            fileSystemParams.AddParameter(EFileSystemParameter.AssetBundleDecryptor, assetBundleDecryptor);
        if (rawBundleDecryptor != null)
            fileSystemParams.AddParameter(EFileSystemParameter.RawBundleDecryptor, rawBundleDecryptor);
        return fileSystemParams;
    }
}
#endif
