// Подключение библиотек
global using Microsoft.EntityFrameworkCore;
global using Microsoft.AspNetCore.Mvc;

// Подключение пространства имен
global using ApiPracticWork.Database;
global using ApiPracticWork.Database.Models;
global using ApiPracticWork.Services.DTO;
global using ApiPracticWork.Services.Mapper;
global using ApiPracticWork.Services_Layer.Services;
global using System.Linq.Expressions;
global using ApiPracticWork.Repositories_Layer;
global using AutoMapper;

global using System.Text;
global using System.Threading.RateLimiting;
global using ApiPracticWork.Authorization;
global using ApiPracticWork.Config;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.OpenApi;