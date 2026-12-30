from main import Node, Solution


def test_examples():
    test = Solution()
    assert test.maxDepth(Node(1, [Node(3, [Node(5), Node(6)]), Node(2), Node(4)])) == 3
    assert test.maxDepth(Node(1)) == 1


def test_edges():
    test = Solution()
    assert test.maxDepth(None) == 0
    assert test.maxDepth(Node(1, [Node(2), Node(3), Node(4)])) == 2


def test_long_chain():
    # Python stops at 1000 nested calls by default, so this stays well below that
    chain = Node(1)
    for i in range(2, 301):
        chain = Node(i, [chain])
    assert Solution().maxDepth(chain) == 300
