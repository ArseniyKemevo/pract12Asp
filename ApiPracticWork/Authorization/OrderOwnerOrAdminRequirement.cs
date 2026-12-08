using Microsoft.AspNetCore.Authorization;

namespace ApiPracticWork.Authorization;

public class OrderOwnerOrAdminRequirement : IAuthorizationRequirement { }