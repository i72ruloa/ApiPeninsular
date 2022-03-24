/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/
#pragma warning disable CS1591

namespace Agsw.Peninsular.Api.Common
{
    /// <summary>
    /// Error Messages
    /// </summary>
    public class ErrorMessages
    {
        public static readonly ErrorInfo ApiConfigurationNotFound = new ErrorInfo("ApiConfigurationNotFound", "The api configuration was not found.");
        public static readonly ErrorInfo EnvironmentConfigurationNotFound = new ErrorInfo("EnvironmentConfigurationNotFound", "The environment configuration for this api wasn't found.");


        public static readonly ErrorInfo InvalidIpAddress = new ErrorInfo("InvalidIpAddress", "The request was made from an invalid Ip Address.");
        public static readonly ErrorInfo InvalidAccessBySchedule = new ErrorInfo("InvalidAccessBySchedule", "You can't make any request at this time.");
        public static readonly ErrorInfo TransactionUnauthorized = new ErrorInfo("TransactionUnauthorized", "You are not authorized to use this transaction.");

        // TOKEN MESSAGES
        public static readonly ErrorInfo TokenNotFound = new ErrorInfo("TokenNotFound", "The token was not found.");
        public static readonly ErrorInfo TokenTicketInvalid = new ErrorInfo("TokenTicketInvalid", "The token ticket could not be extracted from the cache system.");
        public static readonly ErrorInfo TokenExpired = new ErrorInfo("TokenExpired", "The token is expired.");
        public static readonly ErrorInfo TokenInvalidHost = new ErrorInfo("TokenInvalidHost", "The token was created for a different host.");
        public static readonly ErrorInfo TokenInvalidIpAddress = new ErrorInfo("TokenInvalidIpAddress", "The token was created for a different Ip address.");
        public static readonly ErrorInfo TokenInvalidRequest = new ErrorInfo("TokenInvalidRequest", "The token request is invalid.");
        public static readonly ErrorInfo TokenInvalidUserAgent = new ErrorInfo("TokenInvalidUserAgent", "The token was created for a different User-Agent.");
        public static readonly ErrorInfo TokenInvalidKey = new ErrorInfo("TokenInvalidKey", "The token api key is invalid.");
        public static readonly ErrorInfo TokenIsRequired = new ErrorInfo("TokenIsRequired", "A token is required for this transaction.");
        public static readonly ErrorInfo TokenMaximumPerDayReached = new ErrorInfo("TokenMaximumPerDayReached", "You have reached the maximum token number per day.");
        public static readonly ErrorInfo TokenMaximumRequestPerDayReached = new ErrorInfo("TokenMaximumRequestPerDayReached", "You have reached the maximum allowed requests for this token.");

        //
        public static readonly ErrorInfo AuthorizationNotFound = new ErrorInfo("AuthorizationNotFound", "The authorization object was not found on the configuration file.");
        public static readonly ErrorInfo AuthorizationDisabled = new ErrorInfo("AuthorizationDisabled", "The authorization is disabled.");

        // MODELS AND MAPPING
        public static readonly ErrorInfo MappingModelNotFound = new ErrorInfo("MappingModelNotFound", "The mapping model can't be found.");
        public static readonly ErrorInfo MappingModelTypeNotFound = new ErrorInfo("MappingModelTypeNotFound", "The mapping model type can't be found.");
        public static readonly ErrorInfo MappingModelMapperTypeNotFound = new ErrorInfo("MappingModelMapperTypeNotFound", "The mapping model mapper type can't be found.");
        public static readonly ErrorInfo MappingModelInstanceTypeNotFound = new ErrorInfo("MappingModelInstanceTypeNotFound", "The mapping model instance type can't be found.");
        public static readonly ErrorInfo MappingModelInstanceTypeNotCreated = new ErrorInfo("MappingModelInstanceTypeNotCreated", "The mapping model instance type can't be loaded.");
        public static readonly ErrorInfo MappingModelSerializerNotFound = new ErrorInfo("MappingModelSerializerNotFound", "The mapping model instance serializer can't be found or loaded.");
        public static readonly ErrorInfo MappingModelSerializerError = new ErrorInfo("MappingModelSerializerError", "The mapping model serializer throw an exception deserializing the request.");
		public static readonly ErrorInfo MappingModelMapperError = new ErrorInfo("MappingModelMapperError", "Error in the mapping process.");

		//REQUESTS
		public static readonly ErrorInfo RequestContentIsNull = new ErrorInfo("RequestContentIsNull", "The request content is null.");
        public static readonly ErrorInfo RequestNotFound = new ErrorInfo("RequestNotFound", "The request was not found.");
        public static readonly ErrorInfo ResponseGetCorrelationIdIsEmpty = new ErrorInfo("ResponseGetCorrelationIdIsEmpty", "The correlation id to get the results is empty.");
        public static readonly ErrorInfo ResponseNeverReached = new ErrorInfo("ResponseNeverReached", "The response for the request never reached the api.");
        public static readonly ErrorInfo WaitingForResponse = new ErrorInfo("WaitingForResponse", "Waiting for the response of the engine.");
        public static readonly ErrorInfo ResponseExpired = new ErrorInfo("ResponseExpired", "The response has expired.");
        public static readonly ErrorInfo ResponseEnterpriseClientError = new ErrorInfo("ResponseEnterpriseClientError", "The response belongs to a diferent Enterprise and Client.");

		//RESPONSES
		public static readonly ErrorInfo OffersResponseNotFound = new ErrorInfo("OffersResponseNotFound", "The offers response was not found.");
		public static readonly ErrorInfo OrderNotFound = new ErrorInfo("OrderNotFound", "The order was not found.");
		public static readonly ErrorInfo ResponseNotFound = new ErrorInfo("ResponseNotFound", "The response was not found.");

		//ENGINE
		public static readonly ErrorInfo EngineError = new ErrorInfo("EngineError", "The engine sent an error response for this request.");

		//BUSINESS
		public static readonly ErrorInfo BusinessError = new ErrorInfo("BusinessError", "The business layer sent an error response for this request.");

		//OFFERSID EMPTY
		public static readonly ErrorInfo ResponseGetOffersIdIsEmpty = new ErrorInfo("ResponseGetOffersIdIsEmpty", "The offers id to get the results is empty.");
	}
}
