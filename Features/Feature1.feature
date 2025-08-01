Feature: Website search

Go to Practice web and practise Dynamic pagination

@DynamicPagination
Scenario: Go to Dynamic pagination
	Given Open the browser
	When Go to Practice Home Page
	#Then Scroll to Dynamic pagination table option
	Then Click on Dynamic pagination Table

@DynamicPagination
Scenario: second time Go to Dynamic pagination
	Given Open the browser
	When Go to Practice Home Page
	#Then Scroll to Dynamic pagination table option
	Then Click on Dynamic pagination Table

 @SearchingYoutube
Scenario: Search for Mahesh Babu in Youtube
	Given Open the browser
	When Go to Practice Home Page
	Then Searched hero 'Mahesh Babu'

  @SearchingYoutubeDataDrivenTesting
Scenario: Search for Lord Ganesha
	Given Open the browser
	When Go to Practice Home Page
	Then Search for <SearchKey>
	Examples: 
	| SearchKey              |
	| Lord Ganesha           |
	| Lord Subhramanya swamy |

  @SearchingNewPageOnYoutubeDataDrivenTesting
Scenario Outline: Search for Tollywood Couples
	Given Open the browser
	When Go to Practice Home Page
	Then Searching good tollywood couples
	| SearchedKey |  SearchedKey2 |
	| Mahesh Babu |  Mahesh       |
	| Namratha    |  Aswani       |