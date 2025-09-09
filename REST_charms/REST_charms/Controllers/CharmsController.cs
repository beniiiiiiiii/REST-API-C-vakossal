

using RESTsample.Models;

namespace RESTsample.Controllers;

public class CharmController : ControllerBase
{
    public List<string> charms = new List<string>()
    {
        "Wayward Compass",
        "Gathering Swarm",
        "Stalwart Shell",
        "Unbreakable Heart",
        "Quick Focus",
        "Soul Catcher",
        "Shaman Stone",
        "Dashmaster",
        "Mark of Pride",
        "Longnail",
        "Fury of the Fallen",
        "Glowing Womb",
        "Hiveblood",
        "Grubsong",
        "Lifeblood Heart",
        "Lifeblood Core",
        "Dream Wielder",
        "Dreamshield",
        "Fragile Heart",
        "Fragile Greed",
        "Fragile Strength",
        "Shape of Unn",
        "Joni's Blessing",
        "Baldur Shell",
        "Flukenest",
        "Thorns of Agony",
        "Spore Shroom",
        "Grubberfly's Elegy",
        "Soul Eater",
        "Dashmaster",
        "Sprintmaster",
        "Sharp Shadow",
        "Unbreakable Greed",
        "Unbreakable Strength",
        "Nailmaster's Glory",
        "Spell Twister",
        "Deep Focus"
    };


    [HttpGet]
    [Route("charm/id/{id}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute][Required] int id) //fromRoute a urlben keresi az IDT
    {
        return Ok(charms[id]);
    }

    [HttpGet]
    [Route("charm")]
    public async Task<IActionResult> GetByQueryAsync([FromQuery][Required] int id)
    {
        return Ok(charms[id]);
    }

    [HttpGet]
    [Route("charm/all")]
    public async Task<IActionResult> GetAllAsync()
    {
        return Ok(charms);
    }

    [HttpPost]
    [Route("charm/create")]
    public async Task<IActionResult> PostAsync([FromBody][Required] string motorcycle)
    {
        charms.Add(motorcycle);

        return Ok(charms);
    }

    [HttpPut]
    [Route("charm/update")]
    public async Task<IActionResult> UpdateAsync([FromBody][Required] CharmUpdateModel request)
    {
        charms[request.Id] = request.Name;

        return Ok(charms);
    }

    [HttpDelete]
    [Route("charm/delete/{id}")]
    public async Task<IActionResult> DeleteAsync([FromRoute][Required] int id)
    {
        charms.RemoveAt(id);

        return Ok(charms);
    }
}