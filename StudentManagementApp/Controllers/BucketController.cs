using Amazon.S3;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BucketController : ControllerBase
    {
        private readonly IAmazonS3 _amazonS3;
        private readonly IConfiguration _configuration;
        public BucketController(IAmazonS3 amazonS3, IConfiguration configuration)
        {
            _amazonS3 = amazonS3;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBucketAsync(string bucketName)
        {
            var bucketExists = await Amazon.S3.Util.AmazonS3Util.DoesS3BucketExistV2Async(_amazonS3, bucketName);
            if (bucketExists)
            {
                return BadRequest($"Bucket {bucketName} already exits.");
            }
            await _amazonS3.PutBucketAsync(bucketName);
            return Created("buckets", $"Bucket {bucketName} created.");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBucketsAsync()
        {
            //var AccessKey = _configuration.GetValue<string>("AWS:AccessKey");
            //var SecretKey = _configuration.GetValue<string>("AWS:SecretKey");
            //var s3Client = new AmazonS3Client(AccessKey,SecretKey);
            var data = await _amazonS3.ListBucketsAsync();
            var buckets = data.Buckets.Select(b =>
                            {
                                return b.BucketName;
                            }
                            );
            return Ok(buckets);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteBucketsAsync(string bucketName)
        {
            var bucketExists = await Amazon.S3.Util.AmazonS3Util.DoesS3BucketExistV2Async(_amazonS3, bucketName);
            if (!bucketExists)
            {
                return BadRequest($"Bucket {bucketName} not exits.");
            }
            await _amazonS3.DeleteBucketAsync(bucketName);

            return Ok(new { Title = "buckets", Message = $"Bucket {bucketName} is deleted successfully" });
        }
    }
}
