using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using WKG.GatewaySSM.Model;

namespace WKG.GatewaySSM.Services;

public class FtpService
{
    private readonly string _ftpBaseUrl;
    private readonly string _ftpUserId;
    private readonly string _ftpPwd;
    private readonly ILogger<FtpService> _logger;

    public FtpService( IOptions<AppSettings> applicationSettings, ILogger<FtpService> logger )
    {
        _ftpBaseUrl = applicationSettings.Value.FtpPathLocal
            ?? throw new ArgumentNullException(nameof(applicationSettings.Value.FtpPathLocal), "FtpPathLocal is not configured");
        _ftpUserId = applicationSettings.Value.FtpUsrLocal
            ?? throw new ArgumentNullException(nameof(applicationSettings.Value.FtpUsrLocal), "FtpUsrLocal is not configured");
        _ftpPwd = applicationSettings.Value.FtpPswrdLocal
            ?? throw new ArgumentNullException(nameof(applicationSettings.Value.FtpPswrdLocal), "FtpPswrdLocal is not configured");
        _logger = logger;
    }

    public async Task SaveFileAsync( byte[] file, string filePath, string[] directories )
    {
        await CreateDirectoriesRecursivelyAsync(directories);
        string fullFtpPath = Path.Combine(_ftpBaseUrl, filePath);
        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFtpPath);
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential
        {
            UserName = _ftpUserId,
            Password = Base64Decode(_ftpPwd)
        };
        request.UseBinary = true;
        request.KeepAlive = false;
        request.EnableSsl = false;
        using (Stream requestStream = await request.GetRequestStreamAsync())
        {
            await requestStream.WriteAsync(file, 0, file.Length);
        }
        using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
        {
            _logger.LogInformation($"File uploaded successfully to {fullFtpPath}");
            response.Close();
        }
    }

    private async Task CreateDirectoriesRecursivelyAsync( string[] directories )
    {
        string currentPath = _ftpBaseUrl;
        foreach (string dir in directories)
        {
            currentPath = Path.Combine(currentPath, dir);
            try
            {
                FtpWebRequest checkRequest = (FtpWebRequest)WebRequest.Create(currentPath);
                checkRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                checkRequest.Credentials = new NetworkCredential
                {
                    UserName = _ftpUserId,
                    Password = Base64Decode(_ftpPwd)
                };
                try
                {
                    using (FtpWebResponse response = (FtpWebResponse)await checkRequest.GetResponseAsync())
                    {
                        response.Close();
                    }
                }
                catch (WebException)
                {
                    FtpWebRequest createRequest = (FtpWebRequest)WebRequest.Create(currentPath);
                    createRequest.Method = WebRequestMethods.Ftp.MakeDirectory;
                    createRequest.Credentials = new NetworkCredential
                    {
                        UserName = _ftpUserId,
                        Password = Base64Decode(_ftpPwd)
                    };
                    using (FtpWebResponse createResponse = (FtpWebResponse)await createRequest.GetResponseAsync())
                    {
                        _logger.LogInformation($"Created directory: {currentPath}");
                        createResponse.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating directory {currentPath}: {ex.Message}");
                throw;
            }
        }
    }

    private string Base64Decode( string base64EncodedData )
    {
        var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
        return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
    }
}
