def main():
    history = BrowserHistory("leetcode.com")
    history.visit("google.com")
    history.visit("facebook.com")
    history.visit("youtube.com")
    print(history.back(1))
    print(history.back(1))
    print(history.forward(1))
    history.visit("linkedin.com")
    print(history.forward(2))
    print(history.back(2))
    print(history.back(7))


class BrowserHistory:
    def __init__(self, homepage):
        """
        :type homepage: str
        """
        # code here
        pass

    def visit(self, url):
        """
        :type url: str
        :rtype: None
        """
        # code here
        pass

    def back(self, steps):
        """
        :type steps: int
        :rtype: str
        """
        # code here
        return ""

    def forward(self, steps):
        """
        :type steps: int
        :rtype: str
        """
        # code here
        return ""


if __name__ == "__main__":
    main()
