using System.IO;

namespace Mediator.Authentication.DigitalSignature
{
	internal class FileProperties
	{
		public string FileName { get; set; }
		public bool Uploaded { get; set; }
		public string SftpPath { get; set; }
		public byte[] Hash { get; set; }
	}
}
