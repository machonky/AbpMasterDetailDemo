using MasterDetailDemo.MasterEntities;
using System;
using System.Collections.Generic;

public class MasterRowViewModel
{
    public Guid Id { get; set; } = default!;
    public List<DetailEntityDto> Details { get; set; }
}