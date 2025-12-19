using System.Linq;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace TransmogFika;

public struct TransmogRemovePacket(string id) : INetSerializable
{
	public string id = id;
	public void Serialize(NetDataWriter writer)
	{
		writer.Put(id);
	}

	public void Deserialize(NetDataReader reader)
	{
		reader.Get(out id);
	}
}

public struct TransmogPacket(string id, string[] transmogs) : INetSerializable
{
	public string id = id;
	public readonly string[] transmogs = transmogs;

	public TransmogPacket() : this("", new string[8])
	{
	}

	public void Serialize(NetDataWriter writer)
	{
		writer.Put(id);
		for (int i = 0; i < 8; i++)
		{
			writer.Put(transmogs[i]);
		}
	}

	public void Deserialize(NetDataReader reader)
	{
		reader.Get(out id);
		for (int i = 0; i < 8; i++)
		{
			reader.Get(out transmogs[i]);
		}
	}

	public static void OnReceived(TransmogPacket packet, NetPeer peer)
	{
		if (NetworkHandler.transmogs.TryGetValue(packet.id, out Transmog.Plugin.CostumeItem[]? value))
		{
			for (int i = 0; i < 8; i++)
			{
				value[i].Value = packet.transmogs[i];
			}
		}
		else
		{
			value = packet.transmogs.Select(item => new Transmog.Plugin.CostumeItemRemote(item))
				.ToArray<Transmog.Plugin.CostumeItem>();
			NetworkHandler.transmogs[packet.id] = value;
		}

		Transmog.Plugin.costumes[packet.id] = value;
		if (FikaBackendUtils.IsServer)
		{
			NetworkHandler.packets[peer.Id] = packet;
		}
	}
}