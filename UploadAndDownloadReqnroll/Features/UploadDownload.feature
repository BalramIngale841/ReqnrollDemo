Feature: Upload and Download Excel File

You navigate to a webpage.
Download an Excel file.
Modify the price of "Banana" in the Excel file.
Upload the modified file.
Verify that the updated price is reflected on the webpage.
Clean up by deleting the downloaded file after the test.

@tag1
Scenario: Modify product price and upload file
	
    Given I navigate to the upload-download page
    When I download the Excel file
    And I update the price of "Banana" to "200"
    And I upload the modified Excel file
    Then I should see the updated price reflected on the webpage

