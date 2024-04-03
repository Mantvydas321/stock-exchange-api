namespace StockExchange.API.Application.Exceptions
{
	public class InvalidVolumeUpdateCountException : Exception
	{
		public InvalidVolumeUpdateCountException(int VolumeRemaining)
			:base($"Volume cannot be updated below the current volume remaining {VolumeRemaining}.")
		{
		}
	}
}
