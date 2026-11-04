using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace _001241528_Mason_Tehrani_Capstone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YgoProAPIController : ControllerBase
    {
        private readonly HttpClient _client;
        string YgoProUrl = "https://db.ygoprodeck.com/api/v7/cardinfo.php";
        public YgoProAPIController(HttpClient client)
        {
            _client = client;
        }


        [HttpGet("NameSearch/{name}")]
        public async Task<ActionResult<YgoCard>> GetCardByName(string name)
        {
            string NameUrl = $"{YgoProUrl}?name={Uri.EscapeDataString(name)}";
            HttpResponseMessage response = await _client.GetAsync(NameUrl);

            if (response.IsSuccessStatusCode)
            {
                YgoCard CardDisplay = new YgoCard();

                var CardData = await response.Content.ReadFromJsonAsync<ValidYgoProResponse>();

                if (CardData == null || CardData.Data == null || CardData.Data.Count == 0)
                {
                    return NotFound();
                }

                CardDisplay.Id = CardData.Data[0].Id;
                CardDisplay.Name = CardData.Data[0].Name;
                CardDisplay.Type = CardData.Data[0].Type;
                CardDisplay.Desc = CardData.Data[0].Desc;
                CardDisplay.Atk = CardData.Data[0].Atk;
                CardDisplay.Def = CardData.Data[0].Def;
                CardDisplay.Level = CardData.Data[0].Level;
                CardDisplay.Race = CardData.Data[0].Race;
                CardDisplay.Linkval = CardData.Data[0].Linkval;
                CardDisplay.scale = CardData.Data[0].scale;
                CardDisplay.pend_desc = CardData.Data[0].pend_desc;
                CardDisplay.Attribute = CardData.Data[0].Attribute;

                CardDisplay.card_sets = new List<YgoSet>();
                if (CardData.Data[0].card_sets != null)
                {
                    foreach (var set in CardData.Data[0].card_sets)
                    {
                        YgoSet ygoSet = new YgoSet
                        {
                            set_name = set.set_name,
                            set_code = set.set_code,
                            set_rarity = set.set_rarity
                        };
                        CardDisplay.card_sets.Add(ygoSet);
                    }
                }
                CardDisplay.card_images = new List<YgoCardImage>();
                if (CardData.Data[0].card_images != null)
                {
                    foreach (var image in CardData.Data[0].card_images)
                    {
                        YgoCardImage ygoCardImage = new YgoCardImage
                        {
                            id = image.id,
                            image_url = image.image_url,
                            image_url_small = image.image_url_small,
                            image_url_cropped = image.image_url_cropped
                        };
                        CardDisplay.card_images.Add(ygoCardImage);
                    }
                }

                return CardDisplay;

            } else if  (response.StatusCode == System.Net.HttpStatusCode.BadRequest){
                var ErrorResponse = await response.Content.ReadAsStringAsync();
                return BadRequest(ErrorResponse);
            }
            return NotFound();
        }

        [HttpGet("IdSearch/{id}")]
        public async Task<ActionResult<YgoCard>> GetCardById(int id)
        {
            string NameUrl = $"{YgoProUrl}?id={id}";
            HttpResponseMessage response = await _client.GetAsync(NameUrl);
            if (response.IsSuccessStatusCode)
            {
                YgoCard CardDisplay = new YgoCard();

                var CardData = await response.Content.ReadFromJsonAsync<ValidYgoProResponse>();

                if (CardData == null || CardData.Data == null || CardData.Data.Count == 0)
                {
                    return NotFound();
                }

                CardDisplay.Id = CardData.Data[0].Id;
                CardDisplay.Name = CardData.Data[0].Name;
                CardDisplay.Type = CardData.Data[0].Type;
                CardDisplay.Desc = CardData.Data[0].Desc;
                CardDisplay.Atk = CardData.Data[0].Atk;
                CardDisplay.Def = CardData.Data[0].Def;
                CardDisplay.Level = CardData.Data[0].Level;
                CardDisplay.Race = CardData.Data[0].Race;
                CardDisplay.Linkval = CardData.Data[0].Linkval;
                CardDisplay.Attribute = CardData.Data[0].Attribute;

                CardDisplay.card_sets = new List<YgoSet>();
                if (CardData.Data[0].card_sets != null)
                {
                    foreach (var set in CardData.Data[0].card_sets)
                    {
                        YgoSet ygoSet = new YgoSet
                        {
                            set_name = set.set_name,
                            set_code = set.set_code,
                            set_rarity = set.set_rarity
                        };
                        CardDisplay.card_sets.Add(ygoSet);
                    }
                }
                CardDisplay.card_images = new List<YgoCardImage>();
                if (CardData.Data[0].card_images != null)
                {
                    foreach (var image in CardData.Data[0].card_images)
                    {
                        YgoCardImage ygoCardImage = new YgoCardImage
                        {
                            id = image.id,
                            image_url = image.image_url,
                            image_url_small = image.image_url_small,
                            image_url_cropped = image.image_url_cropped
                        };
                        CardDisplay.card_images.Add(ygoCardImage);
                    }
                }

                return CardDisplay;
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var ErrorResponse = await response.Content.ReadAsStringAsync();
                return BadRequest(ErrorResponse);
            }
            return NotFound();
        }

        [HttpGet("SetList")]
        public async Task<ActionResult<List<SetListDto>>> SetList()
        {
            HttpResponseMessage response = await _client.GetAsync(YgoProUrl);

            if (response.IsSuccessStatusCode)
            {
                var allCards =
                    await response.Content.ReadFromJsonAsync<ValidYgoProResponse>();

                if (allCards?.Data == null)
                {
                    return NotFound();
                }

                var setList = allCards.Data
                    .Where(card => card.card_sets != null)
                    .SelectMany(card => card.card_sets)
                    .Where(set => !string.IsNullOrWhiteSpace(set.set_name)
                               && !string.IsNullOrWhiteSpace(set.set_code))
                    .Select(set => new SetListDto
                    {
                        SetName = set.set_name,
                        SetCode = set.set_code
                    })
                    .DistinctBy(set => set.SetCode)
                    .OrderBy(set => set.SetName)
                    .ToList();

                return Ok(setList);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                return BadRequest(errorResponse);
            }

            return NotFound();
        }

        [HttpGet("RarityList")]
        public async Task<ActionResult<List<string>>> RarityList()
        {
            HttpResponseMessage response = await _client.GetAsync(YgoProUrl);

            if (response.IsSuccessStatusCode)
            {
                var allCards =
                    await response.Content.ReadFromJsonAsync<ValidYgoProResponse>();

                if (allCards?.Data == null)
                {
                    return NotFound();
                }

                var rarityList = allCards.Data
                    .Where(card => card.card_sets != null)
                    .SelectMany(card => card.card_sets)
                    .Where(set => !string.IsNullOrWhiteSpace(set.set_rarity))
                    .Select(set => set.set_rarity)
                    .Distinct()
                    .OrderBy(rarity => rarity)
                    .ToList();

                return Ok(rarityList);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                return BadRequest(errorResponse);
            }

            return NotFound();
        }

        [HttpGet("CardImages/name")]
        public async Task<ActionResult<List<string>>> CardImages(string name)
        {
            string NameUrl = $"{YgoProUrl}?name={Uri.EscapeDataString(name)}";
            HttpResponseMessage response = await _client.GetAsync(NameUrl);

            if (response.IsSuccessStatusCode)
            {
                var CardData = await response.Content.ReadFromJsonAsync<ValidYgoProResponse>();

                if (CardData == null || CardData.Data == null || CardData.Data.Count == 0)
                {
                    return NotFound();
                }
                var imageList = CardData.Data
                    .Where(card => card.card_images != null)
                    .SelectMany(card => card.card_images)
                    .Where(image => !string.IsNullOrWhiteSpace(image.image_url))
                    .Select(image => image.image_url)
                    .Distinct()
                    .ToList();

                return Ok(imageList);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                return BadRequest(errorResponse);
            }

            return NotFound();
        }

    }
}
