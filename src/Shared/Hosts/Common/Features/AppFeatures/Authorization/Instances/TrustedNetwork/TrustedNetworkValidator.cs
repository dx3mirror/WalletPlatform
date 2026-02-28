using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Contracts.Utilities.Helpers;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork.Models;

namespace WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork
{
    ///<inheritdoc/>
    public class TrustedNetworkValidator : ITrustedNetworkValidator
    {
        private readonly TrustedNetworkOptions _options;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="options">Настройки.</param>
        public TrustedNetworkValidator(IOptions<TrustedNetworkOptions> options)
        {
            _options = options.Value;
        }

        /// <inheritdoc/>
        public TrustedNetworkValidationResult Validate(HttpRequest request)
        {
            List<string> list = [];
            IPAddress? originalIp = ClientRequestHelper.GetOriginalIp(request);

            IReadOnlyCollection<IPNetwork> source = ParseTrustedNetworks(_options.TrustedNetworks ?? []);

            var isTrustedNetwork = source.Any((ip) => IsInTrustedNetworks(originalIp, ip));
            if (!isTrustedNetwork)
            {
                list.Add($"Попытка аутентификации отклонена." +
                    $"Входящий IP: {originalIp} не входит в перечень доверенных сетей. " +
                    $"Доверенные IP: {_options.TrustedNetworks}.");
                list.AddRange(request.Headers.Select(header => $"Заголовки запроса: {header.Key}, {header.Value}"));
                return TrustedNetworkValidationResult.Error(originalIp, list);
            }

            return TrustedNetworkValidationResult.Success(originalIp);
        }

        private static bool IsInTrustedNetworks(IPAddress? address, IPNetwork network)
        {
            if (address == null)
            {
                return false;
            }

            IPAddress ipaddress = address.IsIPv4MappedToIPv6
                                    ? address.MapToIPv4()
                                    : address;
            return network.Contains(ipaddress);
        }

        private static IPNetwork[] ParseTrustedNetworks(string[] networks)
        {
            if (networks == null || networks.Length == 0)
            {
                return [];
            }

            return networks
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Select(n => n!.Trim())
                    .Select(IPNetwork.Parse)
                    .ToArray();
        }
    }
}
