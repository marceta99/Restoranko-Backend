using Microsoft.AspNetCore.Http;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Web.WebDtos;

public sealed record UpdateProductRequestWebDto(string Name, ProductCategory Category, UnitOfMeasure UnitOfMeasure, IFormFile? Picture);
