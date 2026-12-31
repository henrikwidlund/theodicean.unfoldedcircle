using UnfoldedCircle.Models.Events;
using UnfoldedCircle.Models.Sync;
using UnfoldedCircle.Server.Configuration;

namespace UnfoldedCircle.Server.Json;

/// <summary>
/// Json serializer context for Unfolded Circle server.
/// </summary>
[JsonSerializable(typeof(CommonReq))]
[JsonSerializable(typeof(CommonResp))]
[JsonSerializable(typeof(ConnectEvent))]
[JsonSerializable(typeof(DisconnectEvent))]
[JsonSerializable(typeof(AuthMsg))]
[JsonSerializable(typeof(DriverVersionMsg))]
[JsonSerializable(typeof(DriverMetadataMsg))]
[JsonSerializable(typeof(DeviceStateEventMsg))]
[JsonSerializable(typeof(ConnectEventMsg))]
[JsonSerializable(typeof(GetAvailableEntitiesMsg))]
[JsonSerializable(typeof(AvailableEntitiesMsg))]
[JsonSerializable(typeof(SetupDriverMsg))]
[JsonSerializable(typeof(DriverSetupChangeEvent))]
[JsonSerializable(typeof(MediaPlayerEntityCommandMsgData<MediaPlayerCommandId>))]
[JsonSerializable(typeof(ClimateEntityCommandMsgData))]
[JsonSerializable(typeof(RemoteEntityCommandMsgData))]
[JsonSerializable(typeof(SelectEntityCommandMsgData))]
[JsonSerializable(typeof(CommonRespRequired<ValidationError>))]
[JsonSerializable(typeof(GetDeviceStateMsg))]
[JsonSerializable(typeof(SetDriverUserDataMsg))]
[JsonSerializable(typeof(AbortDriverSetupEvent))]
[JsonSerializable(typeof(GetEntityStatesMsg))]
[JsonSerializable(typeof(EntityStates))]
[JsonSerializable(typeof(UnfoldedCircleConfiguration<UnfoldedCircleGlobalConfiguration, UnfoldedCircleConfigurationItem>))]
[JsonSerializable(typeof(SubscribeEventsMsg))]
[JsonSerializable(typeof(UnsubscribeEventsMsg))]
[JsonSerializable(typeof(EnterStandbyEvent))]
[JsonSerializable(typeof(ExitStandbyEvent))]
[JsonSerializable(typeof(StateChangedEvent<MediaPlayerStateChangedEventMessageDataAttributes>))]
[JsonSerializable(typeof(StateChangedEvent<DeltaMediaPlayerStateChangedEventMessageDataAttributes>))]
[JsonSerializable(typeof(StateChangedEvent<RemoteStateChangedEventMessageDataAttributes>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<sbyte>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<byte>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<short>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<ushort>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<int>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<uint>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<nint>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<long>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<ulong>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<decimal>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<double>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<float>>))]
[JsonSerializable(typeof(StateChangedEvent<SensorStateChangedEventMessageDataAttributes<string>>))]
[JsonSerializable(typeof(StateChangedEvent<ClimateStateChangedEventMessageDataAttributes>))]
[JsonSerializable(typeof(StateChangedEvent<SelectStateChangedEventMessageDataAttributes>))]
[JsonSerializable(typeof(EntityAvailableEvent))]
[JsonSerializable(typeof(EntityRemovedEvent))]
[JsonSourceGenerationOptions(UseStringEnumConverter = true)]
public sealed partial class UnfoldedCircleJsonSerializerContext : JsonSerializerContext
{
    static UnfoldedCircleJsonSerializerContext()
    {
        Default = new UnfoldedCircleJsonSerializerContext(new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Converters = { new SettingTypeFieldConverter() }
        });
    }

    internal static readonly UnfoldedCircleJsonSerializerContext InstanceWithoutCustomConverters = new(new JsonSerializerOptions
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    });
}
