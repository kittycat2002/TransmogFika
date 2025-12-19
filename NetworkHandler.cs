using System.Collections.Generic;
using System.Linq;
using Fika.Core.Main.Utils;
using Fika.Core.Modding.Events;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;

namespace TransmogFika;

public static class NetworkHandler
{
	public static TransmogPacket OwnPacket;
	public static IFikaNetworkManager? NetworkManager;

	public static readonly Dictionary<int, TransmogPacket> packets = [];
	public static readonly Dictionary<string, Transmog.Plugin.CostumeItem[]> transmogs = [];

	public static void PeerConnectedEventHandler(PeerConnectedEvent e)
	{
		Plugin.ManualLogger.LogInfo("Peer connected");
		TransmogPacket packet = OwnPacket;
		if (FikaBackendUtils.IsServer)
		{
			FikaServer server = (FikaServer)e.NetworkManager;
			e.NetworkManager.SendDataToPeer(ref packet, DeliveryMethod.ReliableUnordered, e.Peer);
			foreach (KeyValuePair<int, TransmogPacket> pair in packets.Where(pair => pair.Key != e.Peer.Id))
			{
				packet = pair.Value;
				server.SendDataToPeer(ref packet, DeliveryMethod.ReliableUnordered, e.Peer);
			}
		}
		else
		{
			e.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableUnordered, true);
		}
	}

	public static void FikaNetworkManagerCreatedEventHandler(FikaNetworkManagerCreatedEvent e)
	{
		Plugin.ManualLogger.LogInfo("Network Manager Created");
		transmogs.Clear();
		NetworkManager = e.Manager;
		e.Manager.RegisterPacket<TransmogPacket, NetPeer>(TransmogPacket.OnReceived);
		_ = FikaBackendUtils.IsScav ? Transmog.Plugin.GetPlayerScavProfile() : Transmog.Plugin.GetPlayerPmcProfile();
		OwnPacket = new TransmogPacket(FikaBackendUtils.IsScav ? Transmog.Plugin.ScavId : Transmog.Plugin.PmcId,
			(FikaBackendUtils.IsScav ? Transmog.Plugin.ScavEquipments : Transmog.Plugin.PmcEquipments)
			.Select(equipment => equipment.Value).ToArray());
	}

	public static void FikaNetworkManagerDestroyedEventHandler(FikaNetworkManagerDestroyedEvent e)
	{
		Plugin.ManualLogger.LogInfo("Network Manager Destroyed");
		NetworkManager = null;
		OwnPacket = default;
		foreach (string key in transmogs.Keys)
		{
			Transmog.Plugin.costumes.Remove(key);
		}

		transmogs.Clear();
		packets.Clear();
	}

	public static void Update(int i, string value, bool isScav = false)
	{
		if (NetworkManager is null) return;
		if (isScav != FikaBackendUtils.IsScav) return;
		OwnPacket.transmogs[i] = value;
		TransmogPacket packet = OwnPacket;
		NetworkManager.SendData(ref packet, DeliveryMethod.ReliableUnordered, true);
	}
}