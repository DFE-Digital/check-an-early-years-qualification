import {test, expect} from '@playwright/test';
import {
    checkText,
    inputText,
    checkTextContains,
    checkUrl,
    goToStartPage,
    attributeContains,
    doesNotExist,
    hasAttribute
} from '../../_shared/playwrightWrapper';

test.describe("A spec that tests the webview page", {tag: "@e2e"}, () => {
    test.beforeEach(async ({page, context}) => {
        await goToStartPage(page, context);
        await page.goto("/early-years-qualification-list");
    });

    test("Checks the content on early-years-qualification-list page", async ({page}) => {
        await attributeContains(page, "#back-button", 'href', '/');
        await checkText(page, "#heading", "Early Years Qualification List");
        await checkText(page, "#qualification-list-notification-banner-title", "Important");
        await checkTextContains(page, "#qualification-list-notification-banner-content", "Notification banner body");
        await checkTextContains(page, "#post-heading-content", "This list shows all the qualifications that are approved by the Department for Education as full and relevant");
        await checkTextContains(page, "#post-heading-content", "The download section content");
        await checkText(page, "#download-heading", "Download the early years qualification list");
        await checkText(page, "#qualification-webview-results > h2", "Showing all the qualifications");
        await checkText(page, ".filter__header > h2", "Filter");
        await checkText(page, ".filter__selected-filters h2.govuk-heading-m", "Selected filters");
        await checkText(page, ".filter__selected-filters h2.govuk-heading-m ~ p", "No filters selected.");
        await checkText(page, "#apply-filter-form label[for='SearchTermFilter']", "Keywords");
        await checkText(page, "#apply-filter-form div:nth-child(2) legend", "Qualification awarded in");
        await checkText(page, "input[value='england'] ~ label", "England");
        await checkText(page, "input[value='scotland'] ~ label", "Scotland");
        await checkText(page, "input[value='wales'] ~ label", "Wales");
        await checkText(page, "input[value='northern-ireland'] ~ label", "Northern Ireland");
        await checkText(page, "#apply-filter-form div:nth-child(3) legend", "Qualification start date");
        await checkText(page, "input[value='Pre-September 2014'] ~ label", "Before September 2014");
        await checkText(page, "input[value='Post-September 2014'] ~ label","On or after September 2014");
        await checkText(page, "input[value='Post-September 2024'] ~ label", "On or after September 2024");
        await checkText(page, "#apply-filter-form div:nth-child(4) legend > div", "Qualification level");
        await checkText(page, "#apply-filter-form div:nth-child(4) p > a", "Check English equivalents of Scottish levels");
        await checkText(page, "input[value='2'] ~ label", "Level 2");
        await checkText(page, "input[value='3'] ~ label", "Level 3");
        await checkText(page, "input[value='4'] ~ label", "Level 4");
        await checkText(page, "input[value='5'] ~ label", "Level 5");
        await checkText(page, "input[value='6'] ~ label", "Level 6");
        await checkText(page, "input[value='7'] ~ label", "Level 7");
        await checkText(page, "#apply-filter-form div:nth-child(5) legend", "Qualification status");
        await checkText(page, "input[value='approved-to-start-now'] ~ label", "Approved to start now");
        await checkText(page, "#apply-filter-form button", "Apply filters");
    });

    test("Page is indexable and uses its OpenGraph description", async ({page}) => {
        await doesNotExist(page, "meta[name='robots']");
        await expect(page).toHaveTitle("Early Years Qualification List - Showing all the qualifications - Check an Early Years qualification");
        await hasAttribute(page, "meta[property='og:title']", "content", "EYQL OG Title (page override)");
        await hasAttribute(page, "meta[name='description']", "content", "EYQL OG Description (page override)");
    });

     test("Keyword filter returns expected qualification", async ({page}) => {
        await inputText(page, "#SearchTermFilter", "Education and Childcare (Specialism - Early Years Educator)");
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='search-term']", "Education and Childcare (Specialism - Early Years Educator)");
        await checkText(page, "#qualification-webview-results > h2", "1 qualification found");
        await checkText(page, "#qualification-webview-results .govuk-summary-card h3", "T Level Technical Qualification in Education and Childcare (Specialism - Early Years Educator)");
     });

    [
        {
            nation: 'england',
            expectedNationText: 'England',
            expectedQualificationsCount: 31,
        },
        {
            nation: 'scotland',
            expectedNationText: 'Scotland',
            expectedQualificationsCount: 4,
        },
        {
            nation: 'wales',
            expectedNationText: 'Wales',
            expectedQualificationsCount: 0,
        },
        {
            nation: 'northern-ireland',
            expectedNationText: 'Northern Ireland',
            expectedQualificationsCount: 3,
        },
    ].forEach((scenario) => {
        test(`Check qualifications meet criteria based on nation filter ${scenario.nation}`, async ({ page }) => {
            await page.locator(`input[value='${scenario.nation}']`).click();
            await page.locator("#apply-filter-form button").click();
            await checkUrl(page, "/early-years-qualification-list");
            await checkTextContains(page, "button[value^='nation']", scenario.expectedNationText);

            const rows = page.locator('.govuk-summary-card .govuk-summary-card__content > dl > div:nth-child(3) dd');
            const allRows = await rows.all();

            expect(allRows).toHaveLength(scenario.expectedQualificationsCount)
        });
    });

    test("Filter Pre-September 2014 is selected, qualifications started before Sept 2014 are returned", async ({page}) => {
        await page.locator("input[value='Pre-September 2014']").click();
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='start-date']", "Before September 2014");

        const rows = page.locator('.govuk-summary-card .govuk-summary-card__content > dl > div:nth-child(3) dd');
        const allRows = await rows.all();
        for (const row of allRows) {
            let content = await row.innerText();

            if (content != "-") {
                let date = new Date(content);
                let year = date.getFullYear();
                expect(year).toBeLessThanOrEqual(2014);
                if (year == 2014) {
                    expect(date.getMonth()).toBeLessThanOrEqual(8);
                }
            }
        }
    });

    [
        {
            yearStarted: 'Post-September 2014',
            yearToAssert: 2014,
            monthToAssert: 8,
            expectedLabel: 'On or after September 2014',
        },
        {
            yearStarted: 'Post-September 2024',
            yearToAssert: 2024,
            monthToAssert: 8,
            expectedLabel: 'On or after September 2024',
        },
    ].forEach((scenario) => {
        test(`Check qualifications meet criteria based on start date filter ${scenario.yearStarted}`, async ({ page }) => {
            await page.locator(`input[value='${scenario.yearStarted}']`).click();
            await page.locator("#apply-filter-form button").click();
            await checkUrl(page, "/early-years-qualification-list");
            await checkTextContains(page, "button[value^='start-date']", scenario.expectedLabel);

            const rows = page.locator('.govuk-summary-card .govuk-summary-card__content > dl > div:nth-child(3) dd');
            const allRows = await rows.all();
            for (const row of allRows) {
                let content = await row.innerText();

                if (content != "-") {
                    let date = new Date(content);
                    let year = date.getFullYear();
                    expect(year).toBeGreaterThanOrEqual(scenario.yearToAssert);
                    if (year == scenario.yearToAssert) {
                        expect(date.getMonth()).toBeGreaterThanOrEqual(scenario.monthToAssert);
                    }
                }
            }
        });
    });

    [2,3,4,5,6,7].forEach((level) => {
        test(`Filter level ${level} is selected, qualifications that equals the level are returned`, async ({ page }) => {
            await page.locator(`[value='${level}']`).click();
            await page.locator("#apply-filter-form button").click();
            await checkUrl(page, "/early-years-qualification-list");
            await checkTextContains(page, "button[value^='qualification-level']", `Level ${level}`);

            const rows = page.locator('.govuk-summary-list div:nth-child(1) > dd.govuk-summary-list__value');
            const allRows = await rows.all();
            for (const row of allRows) {
                expect(await row.innerText()).toBe(`${level}`);
            }
        });
    });

    test(`All filters are removed when the remove filters link is selected`, async ({ page }) => {
        await inputText(page, "#SearchTermFilter", "Qualification");
        await page.locator(`input[value='england']`).click();
        await page.locator(`input[value='Post-September 2014']`).click();
        await page.locator(`[value='5']`).click();
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='search-term']", "Qualification");
        await checkTextContains(page, "button[value^='nation']", "England");
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2014");
        await checkTextContains(page, "button[value^='qualification-level']", `5`);
        await checkText(page, "#qualification-webview-results > h2", "1 qualification found");
        await page.locator("input[value='approved-to-start-now']").check();
        await page.locator("#apply-filter-form button").click();
        await checkTextContains(page, "button[value^='qualification-status']", "Approved to start now");
        await page.locator(`a[href='/early-years-qualification-list/clear-filters']`).click();
        await checkText(page, "#qualification-webview-results > h2", "Showing all the qualifications");
        await doesNotExist(page, `button[value^='search-term']`);
        await doesNotExist(page, `button[value^='nation']`);
        await doesNotExist(page, `button[value^='start-date']`);
        await doesNotExist(page, `button[value^='qualification-level']`);
        await doesNotExist(page, `button[value^='qualification-status']`);
        await expect(page.locator("input[value='approved-to-start-now']")).not.toBeChecked();
    });

    test(`No qualifications found based on filters`, async ({ page }) => {
        await inputText(page, "#SearchTermFilter", "This search will return no results");
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkText(page, "#qualification-webview-results > h2", "0 qualifications found");
        await checkText(page, "#qualification-webview-results > p:nth-child(2)", "No qualifications match the filters you selected.");
    });

    test(`Individual filters are removed when the active filter is selected`, async ({ page }) => {
        await inputText(page, "#SearchTermFilter", "Qualification");
        await page.locator(`input[value='england']`).click();
        await page.locator(`input[value='Post-September 2014']`).click();
        await page.locator(`[value='5']`).click();
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='search-term']", "Qualification");
        await checkTextContains(page, "button[value^='nation']", "England");
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2014");
        await checkTextContains(page, "button[value^='qualification-level']", `5`);
        await page.locator("button[value^='search-term']").click();
        await doesNotExist(page, `button[value^='search-term']`);
        await checkTextContains(page, "button[value^='nation']", "England");
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2014");
        await checkTextContains(page, "button[value^='qualification-level']", `5`);
        await page.locator("button[value^='nation']").click();
        await doesNotExist(page, `button[value^='nation']`);
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2014");
        await checkTextContains(page, "button[value^='qualification-level']", `5`);
        await page.locator("button[value^='start-date']").click();
        await doesNotExist(page, `button[value^='start-date']`);
        await checkTextContains(page, "button[value^='qualification-level']", `5`);
        await page.locator("button[value^='qualification-level']").click();
        await doesNotExist(page, `button[value^='qualification-level']`);
    });

    test(`Qualification status filter is removed when the active filter is selected`, async ({ page }) => {
        await page.locator("input[value='approved-to-start-now']").check();
        await page.locator("#apply-filter-form button").click();
        await checkTextContains(page, "button[value^='qualification-status']", "Approved to start now");
        await page.locator("button[value^='qualification-status']").click();
        await doesNotExist(page, `button[value^='qualification-status']`);
        await expect(page.locator("input[value='approved-to-start-now']")).not.toBeChecked();
        await checkText(page, "#qualification-webview-results > h2", "Showing all the qualifications");
    });

    test(`Approved to start now filter only returns qualifications with no end date or an end date in the future`, async ({ page }) => {
        await page.locator("input[value='approved-to-start-now']").check();
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='qualification-status']", "Approved to start now");
        await expect(page.locator("input[value='approved-to-start-now']")).toBeChecked();

        const now = new Date();
        const rows = page.locator('.govuk-summary-card .govuk-summary-card__content > dl > div:nth-child(4) dd');
        const allRows = await rows.all();
        expect(allRows.length).toBeGreaterThan(0);
        for (const row of allRows) {
            const content = await row.innerText();
            if (content != "-") {
                const endDate = new Date(content);
                const endOfMonth = new Date(endDate.getFullYear(), endDate.getMonth() + 1, 0);
                expect(endOfMonth.getTime()).toBeGreaterThanOrEqual(new Date(now.getFullYear(), now.getMonth(), 1).getTime());
            }
        }
    });

    test(`Approved to start now combined with an incompatible filter returns no qualifications`, async ({ page }) => {
        await page.locator("input[value='Pre-September 2014']").click();
        await page.locator("input[value='approved-to-start-now']").check();
        await page.locator("#apply-filter-form button").click();
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='start-date']", "Before September 2014");
        await checkTextContains(page, "button[value^='qualification-status']", "Approved to start now");
        await checkText(page, "#qualification-webview-results > h2", "0 qualifications found");
    });

    test(`Approved to start now hides Post-September 2024 qualifications that have ended`, async ({ page }) => {
        await page.locator("input[value='Post-September 2024']").click();
        await page.locator("#apply-filter-form button").click();
        await expect(page.locator("#qualification-webview-results .govuk-summary-card h3", { hasText: "Qualification 312" })).toHaveCount(1);
        await page.locator("input[value='approved-to-start-now']").check();
        await page.locator("#apply-filter-form button").click();
        await expect(page.locator("#qualification-webview-results .govuk-summary-card h3", { hasText: "Qualification 312" })).toHaveCount(0);
        await expect(page.locator("#qualification-webview-results .govuk-summary-card h3", { hasText: "Qualification 306" })).toHaveCount(1);
    });

    test(`Link to WebView with query params sets the filters correctly`, async ({ page }) => {
        await page.goto("/early-years-qualification-list/link?levelFilter=3&nationFilter=england&searchTermFilter=Cache&startDateFilter=Post-September%202014");
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='search-term']", "Cache");
        await checkTextContains(page, "button[value^='nation']", "England");
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2014");
        await checkTextContains(page, "button[value^='qualification-level']", `3`);
    });

    test(`Link from Find an approved early years course preselects start date and qualification status filters`, async ({ page }) => {
        await page.goto("/early-years-qualification-list/link?startDateFilter=Post-September%202024&qualificationStatusFilter=approved-to-start-now");
        await checkUrl(page, "/early-years-qualification-list");
        await checkTextContains(page, "button[value^='start-date']", "On or after September 2024");
        await checkTextContains(page, "button[value^='qualification-status']", "Approved to start now");
        await expect(page.locator("input[value='Post-September 2024']")).toBeChecked();
        await expect(page.locator("input[value='approved-to-start-now']")).toBeChecked();
        await expect(page.locator("#qualification-webview-results .govuk-summary-card h3", { hasText: "Qualification 312" })).toHaveCount(0);
    });
});