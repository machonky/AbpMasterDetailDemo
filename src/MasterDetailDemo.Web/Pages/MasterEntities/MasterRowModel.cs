using MasterDetailDemo.MasterEntities;
using System;
using System.Collections.Generic;

public class MasterRowModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreationTime { get; set; }
    public List<DetailRowModel> Details { get; set; }
}

public class DetailRowModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}