using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace PRN222_Final.Helpers
{
	public class CloudinaryStorageHelper
	{
		private readonly Cloudinary _cloudinary;

		public CloudinaryStorageHelper(Cloudinary cloudinary)
		{
			_cloudinary = cloudinary;
		}

		public async Task<string> UploadImage(IFormFile file)
		{
			using (var stream = file.OpenReadStream())
			{
				var uploadParams = new ImageUploadParams()
				{
					File = new FileDescription(file.FileName, stream),
					PublicId = $"uploads/{Guid.NewGuid()}",
					Overwrite = true
				};

				var uploadResult = await _cloudinary.UploadAsync(uploadParams);

				return uploadResult.SecureUrl.AbsoluteUri;
			}
		}
	}
}
