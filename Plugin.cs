using BepInEx;
using BepInEx.Logging;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;

namespace TransmogFika;

[BepInPlugin("NekoGaming.XYZ.Tarkov.TransmogFika", "Transmog - Fika Compatibility Module", "1.0.0")]
[BepInDependency("net.hakugyokurou.Transmog")]
public class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource ManualLogger = null!;

	private void Awake()
	{
		ManualLogger = Logger;

		FikaEventDispatcher.SubscribeEvent<PeerConnectedEvent>(NetworkHandler.PeerConnectedEventHandler);
		FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(NetworkHandler.FikaNetworkManagerCreatedEventHandler);
		FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerDestroyedEvent>(NetworkHandler.FikaNetworkManagerDestroyedEventHandler);

		for (int i = 0; i < 8; i++)
		{
			int j = i;
			Transmog.Plugin.PmcEquipments[i].ValueChanged += (_, _, newValue) =>
			{
				NetworkHandler.Update(j, newValue);
			};
			Transmog.Plugin.ScavEquipments[i].ValueChanged += (_, _, newValue) =>
			{
				NetworkHandler.Update(j, newValue, true);
			};
		}
	}
}