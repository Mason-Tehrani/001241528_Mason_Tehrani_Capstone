using _001241528_Mason_Tehrani_Capstone.Data;
using _001241528_Mason_Tehrani_Capstone.HelperMethods;
using _001241528_Mason_Tehrani_Capstone.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Security.Claims;

namespace _001241528_Mason_Tehrani_Capstone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YgoProAPIController : ControllerBase
    {
        private readonly HttpClient _client;
        private readonly ApplicationDbContext _context;
        private readonly EntryLogger _entryLogger;

        private const string YgoProUrl =
            "https://db.ygoprodeck.com/api/v7/cardinfo.php";

        public YgoProAPIController(
            HttpClient client,
            ApplicationDbContext context,
            EntryLogger entryLogger)
        {
            _client = client;
            _context = context;
            _entryLogger = entryLogger;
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

        //


        [HttpGet("SetList")]
        [EnableRateLimiting("YGOPROPolicy")]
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
        [EnableRateLimiting("YGOPROPolicy")]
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

        [HttpPost("ImportCards")]
        [Authorize(Roles = "Admin")]
        [EnableRateLimiting("YGOPROPolicy")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Import()
        {
            // Get logged-in user's ID
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userId, out Guid userGuid))
                return Forbid();

            // Call the reusable import method
            var result = await ImportCards();

            // Log successful import
            if (result.Result is OkObjectResult okResult &&
                okResult.Value is CardImportResult importResult)
            {
                await _entryLogger.AddEntryAsync(
                    userGuid,
                    $"Imported {importResult.CardsAdded} new cards and " +
                    $"{importResult.ImagesAdded} new card images from the API."
                );
            }

            return result.Result ?? Ok(result.Value);
        }

        [NonAction]
        public async Task<ActionResult<CardImportResult>> ImportCards()
        {
            using HttpResponseMessage response =
                await _client.GetAsync(YgoProUrl);

            if (response.IsSuccessStatusCode)
            {
                var allCards = await response.Content
                    .ReadFromJsonAsync<ValidYgoProResponse>();

                if (allCards?.Data == null ||
                    allCards.Data.Count == 0)
                {
                    return NotFound();
                }

                var cardList = allCards.Data;

                // Get existing cards from the database
                var existingCards = await _context.YgoProCards
                    .AsNoTracking()
                    .ToDictionaryAsync(card => card.Id);

                // Get existing card and image ID combinations
                var existingImages = (await _context.YgoProImages
                    .Select(image => new
                    {
                        image.YgoCardId,
                        image.ImageId
                    })
                    .ToListAsync())
                    .Select(image => (image.YgoCardId, image.ImageId))
                    .ToHashSet();

                // Lists for new and updated database entries
                var newCards = new List<YgoProCard>();
                var updatedCards = new List<YgoProCard>();
                var newImages = new List<YgoProImage>();

                int cardsSkipped = 0;
                int imagesSkipped = 0;

                // Loop through all cards returned by the API
                foreach (var card in cardList)
                {
                    // Get all unique set codes from the API
                    var apiSets = card.card_sets?
                        .Select(set => set.set_code)
                        .Distinct()
                        .ToList() ?? new List<string>();

                    // Get all unique artwork IDs from the API
                    var apiImages = card.card_images?
                        .Select(image => image.id)
                        .Distinct()
                        .ToList() ?? new List<int>();

                    // Check if the card already exists
                    if (!existingCards.TryGetValue(
                        card.Id, out var existingCard))
                    {
                        // Create a new card
                        var newCard = new YgoProCard
                        {
                            Id = card.Id,
                            Name = card.Name,
                            Type = card.Type,
                            HumanReadableType =
                                card.HumanReadableType ?? card.Type,
                            Desc = card.Desc,
                            pend_desc = card.pend_desc,
                            Atk = card.Atk,
                            Def = card.Def,
                            Level = card.Level,
                            Linkval = card.Linkval,
                            scale = card.scale,
                            Race = card.Race,
                            Attribute = card.Attribute,
                            card_sets = apiSets,
                            card_images = apiImages
                        };

                        newCards.Add(newCard);

                        // Prevent duplicate cards during the import
                        existingCards.Add(card.Id, newCard);
                    }
                    else
                    {
                        // Get the existing sets and artwork IDs
                        var currentSets = existingCard.card_sets
                            ?? new List<string>();

                        var currentImages = existingCard.card_images
                            ?? new List<int>();

                        // Check if the card has received any new sets
                        bool hasNewSets = apiSets
                            .Except(currentSets)
                            .Any();

                        // Check if the card has received any new artwork
                        bool hasNewImages = apiImages
                            .Except(currentImages)
                            .Any();

                        if (hasNewSets || hasNewImages)
                        {
                            // Merge existing sets with new sets
                            existingCard.card_sets = currentSets
                                .Union(apiSets)
                                .ToList();

                            // Merge existing artwork with new artwork
                            existingCard.card_images = currentImages
                                .Union(apiImages)
                                .ToList();

                            // Only add existing database cards to update list
                            if (!newCards.Contains(existingCard) &&
                                !updatedCards.Contains(existingCard))
                            {
                                updatedCards.Add(existingCard);
                            }
                        }
                        else
                        {
                            // No new sets or artwork were found
                            cardsSkipped++;
                        }
                    }

                    // Check images for both new and existing cards
                    if (card.card_images == null)
                        continue;

                    foreach (var image in card.card_images)
                    {
                        var imageKey = (card.Id, image.id);

                        // Check if the specific artwork already exists
                        if (!existingImages.Contains(imageKey))
                        {
                            newImages.Add(new YgoProImage
                            {
                                CardImageId = Guid.NewGuid(),
                                YgoCardId = card.Id,
                                ImageId = image.id,
                                ImageUrl = image.image_url,
                                ImageUrlSmall = image.image_url_small,
                                ImageUrlCropped = image.image_url_cropped
                            });

                            // Prevent duplicate artwork during the import
                            existingImages.Add(imageKey);
                        }
                        else
                        {
                            imagesSkipped++;
                        }
                    }
                }

                // Begin database transaction
                await using (
                    var transaction =
                        await _context.Database.BeginTransactionAsync())
                {
                    // Insert new cards in batches of 500
                    foreach (var batch in newCards.Chunk(500))
                    {
                        _context.YgoProCards.AddRange(batch);

                        await _context.SaveChangesAsync();

                        _context.ChangeTracker.Clear();
                    }

                    // Update existing cards in batches of 500
                    foreach (var batch in updatedCards.Chunk(500))
                    {
                        foreach (var card in batch)
                        {
                            _context.YgoProCards.Attach(card);

                            // Only update the card sets
                            _context.Entry(card)
                                .Property(c => c.card_sets)
                                .IsModified = true;

                            // Only update the card artwork IDs
                            _context.Entry(card)
                                .Property(c => c.card_images)
                                .IsModified = true;
                        }

                        await _context.SaveChangesAsync();

                        _context.ChangeTracker.Clear();
                    }

                    // Insert new images in batches of 500
                    foreach (var batch in newImages.Chunk(500))
                    {
                        _context.YgoProImages.AddRange(batch);

                        await _context.SaveChangesAsync();

                        _context.ChangeTracker.Clear();
                    }

                    // Commit all database changes
                    await transaction.CommitAsync();
                }

                // Return import results
                var importResult = new CardImportResult
                {
                    TotalCardsFromApi = cardList.Count,
                    CardsAdded = newCards.Count,
                    CardsUpdated = updatedCards.Count,
                    CardsSkipped = cardsSkipped,
                    ImagesAdded = newImages.Count,
                    ImagesSkipped = imagesSkipped,
                    Message = "Card and image import completed successfully."
                };

                return Ok(importResult);
            }
            else if (response.StatusCode ==
                System.Net.HttpStatusCode.BadRequest)
            {
                var errorResponse =
                    await response.Content.ReadAsStringAsync();

                return BadRequest(errorResponse);
            }

            return StatusCode(502, "Failed to retrieve cards from the API.");
        }



    }
}


