using Microsoft.AspNetCore.Mvc;
using ProzzoroDataMining.Data.services.interfaces;

namespace ProzzoroDataMining.Controllers;

[ApiController]
[Route("[controller]")]
public class AnalyticsController: ControllerBase
{
    private readonly IAnaliticService service;

    public AnalyticsController(IAnaliticService service)
    {
        this.service = service;
    }

    [HttpPost("Update")]
    public  async Task<IActionResult> CallUpdate()
    {
        var result =await service.CallUpdate();
       return Ok(result);
    }

    [HttpGet("TopCustomers/{count}")]
    public  async Task<IActionResult> GetTopCustomers(int count)
    {
        var result = await service.GetTopCustomers(count);
        
        return Ok(result);
    }

    [HttpGet("TopSuppliers/{count}")]
    public  async Task<IActionResult> GetTopSuppliers(int count)
    {
        var result = await service.GetTopSuppliers(count);
        
        return Ok(result);
    }

        [HttpGet("SavedMoney")]
    public  async Task<IActionResult> GetTotalSavedMoney()
    {
        var result = await service.GetTotalSavedMoney();
        
        return Ok(result);
    }
}