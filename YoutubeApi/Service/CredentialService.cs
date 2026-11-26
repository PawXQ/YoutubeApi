using CredentialManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeApi.Model;

namespace YoutubeApi.Service
{
    internal class CredentialService
    {
        string accessToken { get; set; }
        string accessTokenKV { get; set; }
        string accessTokenExpireTime { get; set; }
        string accessTokenExpireTimeKV { get; set; }
        string refreshToken { get; set; }
        string refreshTokenKV { get; set; }
        string refreshTokenExpireTime { get; set; }
        string refreshTokenExpireTimeKV { get; set; }
        string clientSecretKV;
        public List<string> credentialPasswds { get; set; } = new List<string>();
        Dictionary<string, string> credentialPasswdsDict { get; set; } = new Dictionary<string, string>();
        long currentSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        string targetId => "AAAA";
        Credential storedCred { get; set; }

        public CredentialService()
        {
            this.storedCred = new Credential() { Username = "YoutubeApi", Target = this.targetId, PersistanceType = PersistanceType.LocalComputer };
            storedCred.Load();
        }

        public async Task<string> GetToken()
        {
            this.LoadToken();
            this.SaveToken();
            await this.RenewToken();
            this.LoadToken();
            this.accessToken = this.credentialPasswdsDict.ContainsKey("AT") ? this.credentialPasswdsDict["AT"] : null;

            return this.accessToken;
        }

        private void LoadToken()
        {
            this.credentialPasswdsDict = storedCred.Password
            .Split(new[] { ',' })
            .Select(x => x.Split('='))
            .ToDictionary(y => y[0], y => y[1]);
        }

        private void SaveToken()
        {
            this.accessToken = credentialPasswdsDict.ContainsKey("AT") ? credentialPasswdsDict["AT"] : null;
            this.accessTokenExpireTime = credentialPasswdsDict.ContainsKey("ATET") ? credentialPasswdsDict["ATET"] : null;
            this.refreshToken = credentialPasswdsDict.ContainsKey("RT") ? credentialPasswdsDict["RT"] : null;
            this.refreshTokenExpireTime = credentialPasswdsDict.ContainsKey("RTET") ? credentialPasswdsDict["RTET"] : null;
        }

        private async Task RenewToken()
        {

            if (this.accessTokenExpireTime == null || long.Parse(this.accessTokenExpireTime) < currentSeconds)
            {
                Auth auth = new Auth(this.credentialPasswdsDict["CS"]);

                GoogleTokenResponse googleTokenResponse = null;

                if (this.refreshTokenExpireTime == null || long.Parse(this.refreshTokenExpireTime) < currentSeconds || string.IsNullOrEmpty(this.refreshToken))
                {
                    googleTokenResponse = await auth.Login();

                    Console.WriteLine(googleTokenResponse.access_token);
                }
                else
                {
                    googleTokenResponse = await auth.Rotate(refreshToken);
                    // rotate
                }

                this.accessTokenKV = "AT=" + googleTokenResponse.access_token;
                this.accessTokenExpireTimeKV = "ATET=" + (googleTokenResponse.expires_in + currentSeconds).ToString();
                this.refreshTokenKV = "RT=" + googleTokenResponse.refresh_token;
                this.refreshTokenExpireTimeKV = "RTET=" + (currentSeconds + 604800).ToString();
                this.clientSecretKV = "CS=" + credentialPasswdsDict["CS"];
                credentialPasswds.Add(this.accessTokenKV);
                credentialPasswds.Add(this.accessTokenExpireTimeKV);
                credentialPasswds.Add(this.refreshTokenKV);
                credentialPasswds.Add(this.refreshTokenExpireTimeKV);
                credentialPasswds.Add(this.clientSecretKV);

                this.storedCred.Password = string.Join(",", credentialPasswds);
                this.storedCred.Save();
            }
        }
    }
}
