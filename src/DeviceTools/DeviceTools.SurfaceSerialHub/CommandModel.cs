namespace DeviceTools.SurfaceSerialHub.CommandModel;

// Define the model used for request and responses.
// It's a bit verbose, but the idea is that everything is connected strongly together so that you don't send an invalid message over if possible.

public interface ISurfaceSerialHubRequestMessage : ISurfaceSerialHubMessage
{
}

public interface ISurfaceSerialHubRequestMessage<TCategory> : ISurfaceSerialHubRequestMessage, ISurfaceSerialHubMessage<TCategory>
	where TCategory : ISurfaceSerialHubTargetCategory
{
}

public interface ISurfaceSerialHubRequestMessage<TCategory, TCommand> : ISurfaceSerialHubMessage<TCategory>, ISurfaceSerialHubMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubCommand<TCategory, TCommand>
{
}

public interface ISurfaceSerialHubRequestMessage<TCategory, TCommand, TSelf> : ISurfaceSerialHubRequestMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubRequestCommand<TCategory, TCommand, TSelf>
	where TSelf : unmanaged, ISurfaceSerialHubRequestMessage<TCategory, TCommand, TSelf>
{
}

public interface ISurfaceSerialHubResponseMessage : ISurfaceSerialHubMessage
{
}

public interface ISurfaceSerialHubResponseMessage<TCategory> : ISurfaceSerialHubResponseMessage, ISurfaceSerialHubMessage<TCategory>
	where TCategory : ISurfaceSerialHubTargetCategory
{
}

public interface ISurfaceSerialHubResponseMessage<TCategory, TCommand> : ISurfaceSerialHubResponseMessage<TCategory>, ISurfaceSerialHubMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubCommand<TCategory, TCommand>
{
}

public interface ISurfaceSerialHubResponseMessage<TCategory, TCommand, TSelf> : ISurfaceSerialHubResponseMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubResponseCommand<TCategory, TCommand, TSelf>
	where TSelf : unmanaged, ISurfaceSerialHubResponseMessage<TCategory, TCommand, TSelf>
{
}

public interface ISurfaceSerialHubResponseRequestMessage<TCategory, TCommand, TRequest, TResponse> : ISurfaceSerialHubRequestMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubRequestResponseCommand<TCategory, TCommand, TRequest, TResponse>
	where TRequest : unmanaged, ISurfaceSerialHubResponseRequestMessage<TCategory, TCommand, TRequest, TResponse>
	where TResponse : unmanaged, ISurfaceSerialHubRequestResponseMessage<TCategory, TCommand, TRequest, TResponse>
{
}

public interface ISurfaceSerialHubRequestResponseMessage<TCategory, TCommand, TRequest, TResponse> : ISurfaceSerialHubResponseMessage<TCategory, TCommand>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubRequestResponseCommand<TCategory, TCommand, TRequest, TResponse>
	where TRequest : unmanaged, ISurfaceSerialHubResponseRequestMessage<TCategory, TCommand, TRequest, TResponse>
	where TResponse : unmanaged, ISurfaceSerialHubRequestResponseMessage<TCategory, TCommand, TRequest, TResponse>
{
}

public interface ISurfaceSerialHubMessage
{
	public static abstract SurfaceSerialHubTargetCategory TargetCategory { get; }
	public static abstract byte CommandId { get; }
	public static abstract bool IsSynchronous { get; }
}

public interface ISurfaceSerialHubMessage<TCategory> : ISurfaceSerialHubMessage
	where TCategory : ISurfaceSerialHubTargetCategory
{
	static SurfaceSerialHubTargetCategory ISurfaceSerialHubMessage.TargetCategory => TCategory.TargetCategory;
}

public interface ISurfaceSerialHubMessage<TCategory, TCommand> : ISurfaceSerialHubMessage<TCategory>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TCommand : ISurfaceSerialHubCommand<TCategory>
{
	static SurfaceSerialHubTargetCategory ISurfaceSerialHubMessage.TargetCategory => TCategory.TargetCategory;
	static byte ISurfaceSerialHubMessage.CommandId => TCommand.CommandId;
	static bool ISurfaceSerialHubMessage.IsSynchronous => TCommand.IsSynchronous;
}

public interface ISurfaceSerialHubTargetCategory
{
	public static abstract SurfaceSerialHubTargetCategory TargetCategory { get; }
}

public interface ISurfaceSerialHubCommand
{
	public static abstract SurfaceSerialHubTargetCategory TargetCategory { get; }
	public static abstract byte CommandId { get; }
	public static virtual bool IsSynchronous => true;
}

public interface ISurfaceSerialHubCommand<TCategory> : ISurfaceSerialHubCommand
	where TCategory : ISurfaceSerialHubTargetCategory
{
	static SurfaceSerialHubTargetCategory ISurfaceSerialHubCommand.TargetCategory => TCategory.TargetCategory;
}

public interface ISurfaceSerialHubCommand<TCategory, TSelf> : ISurfaceSerialHubCommand<TCategory>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TSelf : ISurfaceSerialHubCommand<TCategory, TSelf>
{
}

public interface ISurfaceSerialHubBasicCommand<TCategory, TSelf> : ISurfaceSerialHubCommand<TCategory, TSelf>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TSelf : ISurfaceSerialHubCommand<TCategory, TSelf>
{
}

public interface ISurfaceSerialHubRequestCommand<TCategory, TSelf, TRequest> : ISurfaceSerialHubCommand<TCategory, TSelf>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TSelf : ISurfaceSerialHubRequestCommand<TCategory, TSelf, TRequest>
	where TRequest : unmanaged, ISurfaceSerialHubRequestMessage<TCategory, TSelf, TRequest>
{
}

public interface ISurfaceSerialHubResponseCommand<TCategory, TSelf, TResponse> : ISurfaceSerialHubCommand<TCategory, TSelf>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TSelf : ISurfaceSerialHubResponseCommand<TCategory, TSelf, TResponse>
	where TResponse : unmanaged, ISurfaceSerialHubResponseMessage<TCategory, TSelf, TResponse>
{
}

public interface ISurfaceSerialHubRequestResponseCommand<TCategory, TSelf, TRequest, TResponse> : ISurfaceSerialHubCommand<TCategory, TSelf>
	where TCategory : ISurfaceSerialHubTargetCategory
	where TSelf : ISurfaceSerialHubRequestResponseCommand<TCategory, TSelf, TRequest, TResponse>
	where TRequest : unmanaged, ISurfaceSerialHubResponseRequestMessage<TCategory, TSelf, TRequest, TResponse>
	where TResponse : unmanaged, ISurfaceSerialHubRequestResponseMessage<TCategory, TSelf, TRequest, TResponse>
{
}

public interface ISurfaceSerialHubCommandWithInstanceId : ISurfaceSerialHubCommand
{
}

public interface ISurfaceSerialHubCommandWithoutInstanceId : ISurfaceSerialHubCommand
{
}
