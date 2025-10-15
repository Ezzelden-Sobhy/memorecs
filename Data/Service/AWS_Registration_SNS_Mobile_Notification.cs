using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Newtonsoft.Json;
using System.Net;
using System.Text.RegularExpressions;
using Data.Context;
using Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Hosting;


namespace Data.Service
{
    public class AWS_Registration_SNS_Mobile_Notification
    {

        private string? arnStorage = null;
        private UserManager<ApplicationUser> _userManager;
        private IWebHostEnvironment _environment;
        private WriteDbContext _context;

        public AWS_Registration_SNS_Mobile_Notification(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager, WriteDbContext context)
        {
            _environment = environment;
            _userManager = userManager;
            _context = context;
        }

        public async Task PrepareRegisterWithSNS(string userId, string token, DeviceType deviceType, UserType userType)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var topicName = "";
            var userTypeName = userType.DisplayName();
            var isUser = await _userManager.IsInRoleAsync(user, userTypeName);
            var hasTopic = isUser;
            if (hasTopic)
                if (isUser)
                    topicName = user.UserInfo.UserType.DisplayName();

            try
            {
                if (!string.IsNullOrWhiteSpace(token) && (deviceType == DeviceType.Android || deviceType == DeviceType.IOS))
                {
                    await RegisterWithSNS(user, token, deviceType, hasTopic, topicName);
                    await _userManager.UpdateAsync(user);

                }
            }
            catch (Exception e)
            {

            }

        }
        public async Task<ApplicationUser> RegisterWithSNS(ApplicationUser user, string token, DeviceType deviceType, bool hasTopic, string topic)
        {
            try
            {
                // var userTokenExist = await _context.UserDevice.FirstOrDefaultAsync(e => e.UserId == user.Id);
                // if (userTokenExist != null)
                // {
                //     userTokenExist.DeviceToken =token;
                //     userTokenExist.DeviceType = deviceType;
                //     await _context.SaveChangesAsync();
                // }
                // else
                // {
                //     await _context.AddAsync(new UserDevice()
                //     {
                //         DeviceToken = token,
                //         DeviceType = deviceType,
                //         UserId = user.Id
                //     });
                //     await _context.SaveChangesAsync();
                // }


                var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);

                if (_environment.IsDevelopment())
                {
                    client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
                }

                EndpointArn = user != null && !string.IsNullOrWhiteSpace(user.LoginInfo.EndpointArn) && user.LoginInfo.MobileAppId == token ? user.LoginInfo.EndpointArn : "";
                string endpointArn = EndpointArn;
                string topicArn = "";
                string subscriptionArn = "";
                //String token = "Retrieved from the mobile operating system";
                string applicationArn = deviceType == DeviceType.IOS ? Config.AWSSNSARNIOS : Config.AWSSNSARNAndroid;


                bool updateNeeded = false;
                bool createNeeded = string.IsNullOrWhiteSpace(endpointArn);

                if (createNeeded)
                {
                    // No platform endpoint ARN is stored; need to call createEndpoint.
                    EndpointArn = await CreateEndpoint(token, applicationArn);
                    createNeeded = false;
                }

                try
                {
                    GetEndpointAttributesRequest geaReq = new GetEndpointAttributesRequest();
                    geaReq.EndpointArn = EndpointArn;
                    GetEndpointAttributesResponse geaRes = await client.GetEndpointAttributesAsync(geaReq);
                    updateNeeded = !(geaRes.Attributes["Token"] == token) || !(geaRes.Attributes["Enabled"] == "true");
                }
                catch (NotFoundException)
                {
                    // We had a stored ARN, but the platform endpoint associated with it
                    // disappeared. Recreate it.
                    createNeeded = true;
                }

                if (createNeeded)
                {
                    await CreateEndpoint(token, applicationArn);
                }

                if (hasTopic)
                {
                    //add user to topic
                    topicArn = await CreateTopic(topic);
                    if (!string.IsNullOrWhiteSpace(topicArn))
                    {
                        subscriptionArn = await SubscribeUserToTopic(topicArn, EndpointArn, token);
                        if (!string.IsNullOrWhiteSpace(subscriptionArn))
                        {
                            var model = new SNSSubscription
                            {
                                ApplicationUserId = user.Id,
                                SubscriptionArn = subscriptionArn
                            };
                            //  await _sNSSubscriptionRepository.AddSNSSubscriptionAsync(model);
                        }
                    }
                }

                Console.WriteLine("updateNeeded = " + updateNeeded);

                if (updateNeeded)
                {
                    // The platform endpoint is out of sync with the current data;
                    // update the token and enable it.
                    Console.WriteLine("Updating platform endpoint " + endpointArn);
                    Dictionary<string, string> attribs = new Dictionary<string, string>();
                    attribs["Token"] = token;
                    attribs["Enabled"] = "true";
                    SetEndpointAttributesRequest saeReq = new SetEndpointAttributesRequest();
                    saeReq.EndpointArn = EndpointArn;
                    saeReq.Attributes = attribs;
                    await client.SetEndpointAttributesAsync(saeReq);
                }

                user.LoginInfo.EndpointArn = EndpointArn;

                if (hasTopic)
                {
                    user.LoginInfo.HasTopic = hasTopic;
                    user.LoginInfo.TopicArn = topicArn;


                }
                return user;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return user;

        }

        private async Task<string?> CreateEndpoint(string token, string applicationArn)
        {
            string? endpointArn = null;

            try
            {
                var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);

                if (_environment.IsDevelopment())
                {
                    client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
                }
                Console.WriteLine("Creating platform endpoint with token " + token);
                CreatePlatformEndpointRequest cpeReq = new CreatePlatformEndpointRequest();
                cpeReq.PlatformApplicationArn = applicationArn;
                cpeReq.Token = token;
                CreatePlatformEndpointResponse cpeRes = await client.CreatePlatformEndpointAsync(cpeReq);
                endpointArn = cpeRes.EndpointArn;
            }
            catch (InvalidParameterException ipe)
            {
                string message = ipe.Message;
                Console.WriteLine("Exception message: " + message);
                Regex rgx = new Regex(".*Endpoint (arn:aws:sns[^ ]+) already exists with the same [Tt]oken.*",
                RegexOptions.IgnoreCase);
                MatchCollection m = rgx.Matches(message);
                if (m.Count > 0 && m[0].Groups.Count > 1)
                {
                    // The platform endpoint already exists for this token, but with
                    // additional custom data that createEndpoint doesn't want to overwrite.
                    // Just use the existing platform endpoint.
                    endpointArn = m[0].Groups[1].Value;
                }
                else
                {
                    // Rethrow the exception, the input is actually bad.
                }
            }
            catch
            {
                return endpointArn;

            }
            EndpointArn = endpointArn;
            return endpointArn;
        }

        private async Task<string?> CreateTopic(string name)
        {
            string? topicArn = null;

            try
            {
                var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);

                if (_environment.IsDevelopment())
                {
                    client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
                }
                Topic topic = await client.FindTopicAsync(name);
                if (topic == null || string.IsNullOrWhiteSpace(topic.TopicArn))
                {
                    Console.WriteLine("Creating topic with name " + name);
                    CreateTopicRequest cpeReq = new CreateTopicRequest();
                    cpeReq.Name = name;

                    CreateTopicResponse cpeRes = await client.CreateTopicAsync(cpeReq);
                    topicArn = cpeRes.TopicArn;
                }
                else
                {
                    topicArn = topic.TopicArn;
                }

            }
            catch (InvalidParameterException ipe)
            {
                string message = ipe.Message;
                Console.WriteLine("Exception message: " + message);

            }
            return topicArn;
        }


        private async Task<string?> SubscribeUserToTopic(string topicArn, string endpointArn, string token)
        {

            string? subscriptionArn = null;
            try
            {
                var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);

                if (_environment.IsDevelopment())
                {
                    client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
                }
                ListSubscriptionsByTopicResponse listSubscriptionsByTopic = await client.ListSubscriptionsByTopicAsync(topicArn);
                var userExist = listSubscriptionsByTopic.Subscriptions.Find(e => e.TopicArn == topicArn && e.Endpoint == endpointArn);
                if (listSubscriptionsByTopic == null || userExist == null)
                {
                    Console.WriteLine("Adding subscribe with topicArn " + topicArn);
                    SubscribeRequest cpeReq = new SubscribeRequest();
                    cpeReq.TopicArn = topicArn;
                    cpeReq.Endpoint = endpointArn;
                    cpeReq.ReturnSubscriptionArn = true;
                    cpeReq.Protocol = "application";

                    SubscribeResponse cpeRes = await client.SubscribeAsync(cpeReq);
                    if (cpeRes.HttpStatusCode == HttpStatusCode.OK)
                    {
                        subscriptionArn = cpeRes.SubscriptionArn;
                        if (!string.IsNullOrWhiteSpace(subscriptionArn))
                        {
                            return cpeRes.SubscriptionArn;

                        }
                    }
                }
                else
                {
                    subscriptionArn = userExist.SubscriptionArn;
                    return subscriptionArn;
                }

            }
            catch (InvalidParameterException ipe)
            {
                string message = ipe.Message;
                Console.WriteLine("Exception message: " + message);
                return subscriptionArn;
            }
            return subscriptionArn;
        }


        // public async Task<IdentityResultViewModel> SendNotifications(NotificationViewModelV2 model)
        // {
        //     var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);
        //
        //     if (_environment.IsDevelopment())
        //     {
        //          client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
        //     }
        //     var result = new IdentityResultViewModel();
        //     var endPointTemp = new Endpoint();
        //     GetEndpointAttributesResponse attrs = new();
        //     PublishResponse response = new();
        //     try
        //     {
        //         foreach (var item in model.Endpoint)
        //         {
        //             endPointTemp = item;
        //             if (item.DeviceType == DeviceType.IOS)
        //             {
        //                 if (!String.IsNullOrWhiteSpace(item.EndpointArn))
        //                 {
        //                     try
        //                     {
        //                         attrs = await client.GetEndpointAttributesAsync(
        //                          new GetEndpointAttributesRequest
        //                          {
        //                              EndpointArn = item.EndpointArn
        //                          });
        //                     }
        //                     catch
        //                     {
        //
        //                     }
        //                     RootObjectAPNS objctApns = new RootObjectAPNS(model.Title, model.Message);
        //                     var jsonMessage = JsonConvert.SerializeObject(objctApns);
        //                     Dictionary<string, MessageAttributeValue> messageAttr = new()
        //                     {
        //                         { "apns-priority", new MessageAttributeValue() { DataType = "String", StringValue = "10" } }
        //                     };
        //                     var request = new PublishRequest
        //                     {
        //                         MessageAttributes = messageAttr,
        //                         Message = jsonMessage,
        //                         Subject = "SNS Notification",
        //                         TargetArn = item.EndpointArn,
        //                         MessageStructure = "json"
        //                     };
        //                     if (attrs.Attributes.Count != 0 && attrs.Attributes.ContainsKey("Enabled") && attrs.Attributes["Enabled"] == "true")
        //                         response = await client.PublishAsync(request);
        //                 }
        //             }
        //             else if (item.DeviceType == DeviceType.Android)
        //             {
        //
        //
        //                 if (!String.IsNullOrWhiteSpace(item.EndpointArn))
        //                 {
        //                     try
        //                     {
        //                         attrs = await client.GetEndpointAttributesAsync(
        //                          new GetEndpointAttributesRequest
        //                          {
        //                              EndpointArn = item.EndpointArn
        //                          });
        //                     }
        //                     catch
        //                     {
        //
        //                     }
        //
        //                     RootObject objct = new RootObject(model.Title, model.Message);
        //                     var jsonMessage = JsonConvert.SerializeObject(objct);
        //                     Dictionary<string, MessageAttributeValue> messageAttr = new()
        //                     {
        //                         { "priority", new MessageAttributeValue() { DataType = "String", StringValue = "high" } }
        //                     };
        //                     var request = new PublishRequest
        //                     {
        //                         MessageAttributes = messageAttr,
        //                         Message = jsonMessage,
        //                         Subject = "SNS Notification",
        //                         TargetArn = item.EndpointArn,
        //                         MessageStructure = "json",
        //                     };
        //                     if (attrs.Attributes.Count != 0 && attrs.Attributes.ContainsKey("Enabled") && attrs.Attributes["Enabled"] == "true")
        //                         response = await client.PublishAsync(request);
        //                 }
        //             }
        //
        //
        //
        //         }
        //         result.Succeeded = true;
        //         return result;
        //     }
        //
        //     catch (Exception ex)
        //     {
        //
        //         result.Succeeded = false;
        //         result.Errors = new List<ErrorRequestViewModel> {
        //                             new ErrorRequestViewModel{
        //                                 Code ="Failed",
        //                                 Description = $"{ex.Message}&end={endPointTemp.EndpointArn}&{attrs}"
        //                             }
        //                       };
        //         return result;
        //     }
        //
        // }
        public async Task DeleteEndpoint(ApplicationUser user)
        {
            try
            {
                var client = new AmazonSimpleNotificationServiceClient(region: Config.RegionEndpoint);

                if (_environment.IsDevelopment())
                {
                    client = new AmazonSimpleNotificationServiceClient(Config.AWSAccessKey, Config.AWSSecretKey, region: Config.RegionEndpoint);
                }
                List<SNSSubscription> topicsArnSubscription = new List<SNSSubscription>();
                if (user.SNSSubscription != null && user.SNSSubscription.Count() > 0)
                {
                    topicsArnSubscription.AddRange(user.SNSSubscription);
                }

                if (topicsArnSubscription != null && topicsArnSubscription.Count > 0)
                {
                    foreach (var item in topicsArnSubscription)
                    {
                        try
                        {
                            UnsubscribeRequest cpeReqUn = new UnsubscribeRequest();

                            Console.WriteLine("Unsubscribe User  " + item.SubscriptionArn);
                            cpeReqUn.SubscriptionArn = item.SubscriptionArn;
                            UnsubscribeResponse cpeResUn = await client.UnsubscribeAsync(cpeReqUn);

                            // await _sNSSubscriptionRepository.DeleteSNSSubscriptionAsync(item.Id);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(e);
                        }

                    }

                }


                if (!string.IsNullOrWhiteSpace(user.LoginInfo.EndpointArn))
                {
                    try
                    {
                        Console.WriteLine("Deleteing Endpoint " + user.LoginInfo.EndpointArn);
                        DeleteEndpointRequest cpeReq = new DeleteEndpointRequest();
                        cpeReq.EndpointArn = user.LoginInfo.EndpointArn;

                        DeleteEndpointResponse cpeRes = await client.DeleteEndpointAsync(cpeReq);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                    }

                }

            }
            catch (InvalidParameterException ipe)
            {
                string message = ipe.Message;
                Console.WriteLine("Exception message: " + message);

            }
        }


        // Get/Set arn
        public string EndpointArn
        {
            get
            {
                return arnStorage;
            }
            set
            {
                arnStorage = value;
            }
        }


        public class Aps
        {
            public Alert alert
            {
                get;
                set;
            }

        }
        public class APNS_SANDBOX
        {
            public Aps aps
            {
                get;
                set;
            }
        }
        public class Alert
        {
            public string title { get; set; }
            public string body { get; set; }
        }
        public class RootObjectAPNS
        {
            public string @default
            {
                get;
                set;
            }
            public string APNS_SANDBOX
            {
                get;
                set;
            }
            public RootObjectAPNS(string title, string message)
            {
                @default = message;
                APNS_SANDBOX APNS_SANDBOX = new()
                {
                    aps = new()
                    {
                        alert = new()
                        {
                            title = title,
                            body = message
                        }
                    },
                };

                this.APNS_SANDBOX = JsonConvert.SerializeObject(APNS_SANDBOX);

            }
        }
        public class RootObject
        {

            public string @default
            {
                get;
                set;
            }

            public string GCM
            {
                get;
                set;
            }

            public RootObject(string title, string message)
            {
                @default = message;
                GCM gcm = new()
                {
                    priority = "high",

                    notification = new()
                    {
                        title = title,
                        body = message,
                        sound = "default"
                    },
                };

                GCM = JsonConvert.SerializeObject(gcm);
            }


        }

        public class GCMData
        {
            public string title
            {
                get;
                set;
            }
            public string body
            {
                get;
                set;
            }

            public string sound
            {
                get;
                set;
            }
        }
        public class GCM
        {
            public string priority
            {

                get;
                set;
            }


            public GCMData notification
            {

                get;
                set;
            }

        }


    }
}
